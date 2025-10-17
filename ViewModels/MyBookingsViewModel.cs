using AllSet.Services;
using System.Collections.ObjectModel;

namespace AllSet.ViewModels
{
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





