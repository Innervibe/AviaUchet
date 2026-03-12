using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AviaUchet.Models;
using AviaUchet.Services;
using System.Collections.ObjectModel;

namespace AviaUchet.ViewModels
{
    [QueryProperty(nameof(Name), "Name")]
    [QueryProperty(nameof(FlightNumber), "FlightNumber")]
    [QueryProperty(nameof(SeatNumber), "SeatNumber")]
    public partial class AddPassengerPageViewModel : ObservableObject
    {
        [RelayCommand]
        public async Task OpenQRScannerAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.QRScannerPage));
        }

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string flightNumber = string.Empty;

        [ObservableProperty]
        private string seatNumber = string.Empty;

        [ObservableProperty]
        private string selectedServiceClass = "Эконом";

        [ObservableProperty]
        private DateTime flightDate = DateTime.Today;

        [ObservableProperty]
        private bool hasBaggage;

        public ObservableCollection<string> ServiceClassOptions { get; } = new()
        {
            "Эконом", "Бизнес", "Первый"
        };

        [RelayCommand]
        public async Task SavePassengerAsync()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(FlightNumber) ||
                string.IsNullOrWhiteSpace(SeatNumber))
            {
                await Shell.Current.DisplayAlert("Ошибка", "Заполните все обязательные поля", "OK");
                return;
            }

            var passenger = new Passenger
            {
                Name = Name,
                FlightNumber = FlightNumber,
                SeatNumber = SeatNumber,
                ServiceClass = SelectedServiceClass,
                FlightDate = FlightDate,
                HasBaggage = HasBaggage,
                IsBoarded = false,
                RegisteredAt = DateTime.Now
            };

            await App.Database.SavePassengerAsync(passenger);

            DataUpdater.NotifyDataUpdated();

            Name = string.Empty;
            FlightNumber = string.Empty;
            SeatNumber = string.Empty;
            SelectedServiceClass = "Эконом";
            FlightDate = DateTime.Today;
            HasBaggage = false;

            await Shell.Current.DisplayAlert("Успешно", "Пассажир добавлен", "OK");
        }
    }
}