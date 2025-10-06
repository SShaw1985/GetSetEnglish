using AllSet.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AllSet.ViewModels
{
    public sealed class CalendarViewModel : AllSet.ViewModelBase
    {
        private readonly IGoogleCalendarService googleCalendarService;

        public ObservableCollection<CalendarSlot> AvailableSlots { get; } = new();
        public ICommand BookCommand { get; }

        public CalendarViewModel(IGoogleCalendarService googleCalendarService)
        {
            this.googleCalendarService = googleCalendarService;
            BookCommand = new Command<CalendarSlot>(async slot => await NavigateToBookingAsync(slot));
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var slots = await googleCalendarService.GetAvailableSlotsAsync(DateTime.Now, DateTime.Now.AddDays(7));
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AvailableSlots.Clear();
                foreach (var s in slots) AvailableSlots.Add(s);
            });
        }

        private async Task NavigateToBookingAsync(CalendarSlot slot)
        {
            var navParams = new Dictionary<string, object> { { "slot", slot } };
            await Shell.Current.GoToAsync("BookingPage", navParams);
        }
    }
}


