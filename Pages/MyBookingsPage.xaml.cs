using AllSet.ViewModels;

namespace AllSet.Pages
{
    public partial class MyBookingsPage : ContentPage
    {
        public MyBookingsPage(MyBookingsViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}

