using AllSet.Services;
using System.Windows.Input;

namespace AllSet.ViewModels
{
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
                // Fody will automatically raise PropertyChanged for SelectedSlot
            }
        }

        private async Task ConfirmAsync()
        {
            var id = await googleCalendarService.CreateBookingAsync(SelectedSlot, StudentName, Notes);
            var msg = $"Booking #{id[..6]} for {SelectedSlot.Display} confirmed.";
            await Shell.Current.GoToAsync("BookingConfirmationPage", new Dictionary<string, object> { { "message", msg } });
        }
    }
}



