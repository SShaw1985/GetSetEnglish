using AllSet.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PropertyChanged;

namespace AllSet.ViewModels
{
    public sealed class CalendarViewModel : AllSet.ViewModelBase
    {
        private readonly IGoogleCalendarService googleCalendarService;

        public DateTime CurrentMonth { get; private set; } = DateTime.Today;

        public ObservableCollection<CalendarSlot> AvailableSlots { get; } = new();
        public ObservableCollection<CalendarDay> CalendarDays { get; } = new();
        public DateTime SelectedDate { get; set; } = DateTime.Today;
        public string CurrentMonthYear => CurrentMonth.ToString("MMMM yyyy");
        public ICommand BookCommand { get; }
        public ICommand DaySelectedCommand { get; }
        public ICommand PreviousMonthCommand { get; }
        public ICommand NextMonthCommand { get; }

        public CalendarViewModel(IGoogleCalendarService googleCalendarService)
        {
            this.googleCalendarService = googleCalendarService;
            BookCommand = new Command<CalendarSlot>(async slot => await NavigateToBookingAsync(slot));
            DaySelectedCommand = new Command<CalendarDay>(async day => await SelectDayAsync(day));
            PreviousMonthCommand = new Command(async () => await ChangeMonthAsync(-1));
            NextMonthCommand = new Command(async () => await ChangeMonthAsync(1));
            _ = LoadCalendarAsync();
        }

        private async Task LoadCalendarAsync()
        {
            await GenerateCalendarDaysAsync();
            await LoadSlotsForSelectedDateAsync();
        }

        private async Task GenerateCalendarDaysAsync()
        {
            var days = new List<CalendarDay>();
            var firstDayOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            var startDate = firstDayOfMonth.AddDays(-(int)firstDayOfMonth.DayOfWeek);
            var today = DateTime.Today;

            // Generate 42 days (6 weeks) to fill the calendar grid
            for (int i = 0; i < 42; i++)
            {
                var date = startDate.AddDays(i);
                var day = new CalendarDay
                {
                    Date = date,
                    IsSelected = date.Date == SelectedDate.Date,
                    IsToday = date.Date == today,
                    IsCurrentMonth = date.Month == CurrentMonth.Month
                };
                days.Add(day);
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                CalendarDays.Clear();
                foreach (var day in days) CalendarDays.Add(day);
                // Fody will automatically raise PropertyChanged for CurrentMonthYear
            });
        }

        private async Task SelectDayAsync(CalendarDay day)
        {
            // Update selection
            foreach (var d in CalendarDays)
            {
                d.IsSelected = d.Date.Date == day.Date.Date;
            }
            
            SelectedDate = day.Date;
            
            // If the selected date is from a different month, change the current month
            if (day.Date.Month != CurrentMonth.Month || day.Date.Year != CurrentMonth.Year)
            {
                CurrentMonth = new DateTime(day.Date.Year, day.Date.Month, 1);
                await GenerateCalendarDaysAsync();
                // ensure selection reflects immediately in new month grid
                foreach (var d in CalendarDays)
                {
                    d.IsSelected = d.Date.Date == SelectedDate.Date;
                }
            }
            
            await LoadSlotsForSelectedDateAsync();
        }

        private async Task LoadSlotsForSelectedDateAsync()
        {
            try
            {
                var slots = await googleCalendarService.GetAvailableSlotsAsync(SelectedDate, SelectedDate.AddDays(1));
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AvailableSlots.Clear();
                    foreach (var s in slots) AvailableSlots.Add(s);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load slots: {ex.Message}");
            }
        }

        private async Task ChangeMonthAsync(int direction)
        {
            CurrentMonth = CurrentMonth.AddMonths(direction);
            await GenerateCalendarDaysAsync();
        }

        private async Task NavigateToBookingAsync(CalendarSlot slot)
        {
            var navParams = new Dictionary<string, object> { { "slot", slot } };
            await Shell.Current.GoToAsync("BookingPage", navParams);
        }
    }
}



