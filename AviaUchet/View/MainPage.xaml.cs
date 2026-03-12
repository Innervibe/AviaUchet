using AviaUchet.Models;
using AviaUchet.ViewModels;

namespace AviaUchet.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// ���������� ��� ��������� ��������. ��������� ������.
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is MainPageViewModel viewModel)
            {
                await viewModel.LoadPassengersAsync();
            }
        }

        /// <summary>
        /// ���������� ��������� ������� �������.
        /// </summary>
        private async void OnBoardingStatusChanged(object sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is Passenger passenger)
            {
                await App.Database.SavePassengerAsync(passenger);
            }
        }
    }
}