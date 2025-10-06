using System.ComponentModel;

namespace AllSet
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void RaisePropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

namespace AllSet.ViewModels
{
    using AllSet.Services;
    using System.Collections.ObjectModel;
    using System.Windows.Input;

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

    public sealed class BookingViewModel : AllSet.ViewModelBase, IQueryAttributable
    {
        private readonly IGoogleCalendarService googleCalendarService;

        public CalendarSlot SelectedSlot { get; private set; } = new();
        public string StudentName { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public ICommand ConfirmCommand { get; }

        public BookingViewModel(IGoogleCalendarService googleCalendarService)
        {
            this.googleCalendarService = googleCalendarService;
            ConfirmCommand = new Command(async () => await ConfirmAsync());
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("slot", out var s) && s is CalendarSlot cs)
            {
                SelectedSlot = cs;
                RaisePropertyChanged(nameof(SelectedSlot));
            }
        }

        private async Task ConfirmAsync()
        {
            var id = await googleCalendarService.CreateBookingAsync(SelectedSlot, StudentName, Notes);
            var msg = $"Booking #{id[..6]} for {SelectedSlot.Display} confirmed.";
            await Shell.Current.GoToAsync("BookingConfirmationPage", new Dictionary<string, object> { { "message", msg } });
        }
    }

    public sealed class BookingConfirmationViewModel : AllSet.ViewModelBase, IQueryAttributable
    {
        private string confirmationMessage = string.Empty;
        public string ConfirmationMessage { get => confirmationMessage; set { confirmationMessage = value; RaisePropertyChanged(); } }
        public ICommand BackCommand { get; }

        public BookingConfirmationViewModel()
        {
            BackCommand = new Command(async () => await Shell.Current.GoToAsync("//CalendarPage"));
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("message", out var m) && m is string s)
            {
                ConfirmationMessage = s;
            }
        }
    }

    public sealed class MyBookingsViewModel : AllSet.ViewModelBase
    {
        private readonly IGoogleCalendarService googleCalendarService;
        public ObservableCollection<Booking> Bookings { get; } = new();

        public MyBookingsViewModel(IGoogleCalendarService googleCalendarService)
        {
            this.googleCalendarService = googleCalendarService;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var items = await googleCalendarService.GetMyBookingsAsync();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Bookings.Clear();
                foreach (var b in items) Bookings.Add(b);
            });
        }
    }
}

