using AllSet.ViewModels;

namespace AllSet.Pages
{
    public partial class BookingConfirmationPage : ContentPage
    {
        public BookingConfirmationPage(BookingConfirmationViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}

