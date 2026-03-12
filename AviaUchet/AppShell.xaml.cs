namespace AviaUchet
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.ChangePassengerPage), typeof(Views.ChangePassengerPage));
            Routing.RegisterRoute(nameof(Views.QRScannerPage), typeof(Views.QRScannerPage));
        }
    }
}