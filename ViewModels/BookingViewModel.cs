using AllSet.Services;
using System.Windows.Input;

namespace AllSet.ViewModels
{
    public sealed class BookingViewModel : AllSet.ViewModelBase, IQueryAttributable
    {
        private readonly IGoogleCalendarService googleCalendarService;

        public CalendarSlot SelectedSlot { get; private set; } = new();
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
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
            // Validate required fields
            if (string.IsNullOrWhiteSpace(StudentName))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter your name.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(StudentEmail))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter your email address.", "OK");
                return;
            }

            // Basic email validation
            if (!IsValidEmail(StudentEmail))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter a valid email address.", "OK");
                return;
            }

            try
            {
                var id = await googleCalendarService.CreateBookingAsync(SelectedSlot, StudentName, Notes, StudentEmail);
                var msg = $"Booking #{id[..6]} for {SelectedSlot.Display} confirmed. Check your email for the calendar invitation.";
                await Shell.Current.GoToAsync("BookingConfirmationPage", new Dictionary<string, object> { { "message", msg } });
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Booking Error", $"Failed to create booking: {ex.Message}", "OK");
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}



