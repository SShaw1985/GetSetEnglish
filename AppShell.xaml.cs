namespace AllSet
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Register routes for non-tab pages
            Routing.RegisterRoute("BookingPage", typeof(AllSet.Pages.BookingPage));
            Routing.RegisterRoute("BookingConfirmationPage", typeof(AllSet.Pages.BookingConfirmationPage));
        }
    }
}
