using AllSet.ViewModels;

namespace AllSet.Pages
{
    public partial class BookingPage : ContentPage
    {
        public BookingPage(BookingViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}

