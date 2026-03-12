using AviaUchet.ViewModels;

namespace AviaUchet.Views
{
    public partial class ChangePassengerPage : ContentPage
    {
        public ChangePassengerPage()
        {
            InitializeComponent();
            BindingContext = new ChangePassengerPageViewModel();
        }
    }
}