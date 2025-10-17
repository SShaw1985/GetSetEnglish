using System.Windows.Input;

namespace AllSet.ViewModels
{
    public sealed class BookingConfirmationViewModel : AllSet.ViewModelBase, IQueryAttributable
    {
        public string ConfirmationMessage { get; set; } = string.Empty;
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
}



