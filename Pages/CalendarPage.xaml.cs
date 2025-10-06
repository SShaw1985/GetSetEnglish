using AllSet.ViewModels;

namespace AllSet.Pages
{
    public partial class CalendarPage : ContentPage
    {
        public CalendarPage(CalendarViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}

