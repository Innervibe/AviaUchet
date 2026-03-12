using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AviaUchet.Models;
using AviaUchet.Services;
using System.Collections.ObjectModel;

namespace AviaUchet.ViewModels
{
    [QueryProperty(nameof(PassengerParam), "Passenger")]
    public partial class ChangePassengerPageViewModel : ObservableObject
    {
        private Passenger _passenger = new();

        public Passenger PassengerParam
        {
            get => _passenger;
            set
            {
                _passenger = value;
                if (value != null)
                {
                    Name = value.Name;
                    FlightNumber = value.FlightNumber;
                    SeatNumber = value.SeatNumber;
                    IsBoarded = value.IsBoarded;
                    ServiceClass = value.ServiceClass;
                    FlightDate = value.FlightDate;
                    HasBaggage = value.HasBaggage;
                }
                OnPropertyChanged();
                OnPropertyChanged(nameof(PassengerId));
            }
        }

        public int PassengerId => _passenger?.Id ?? 0;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string flightNumber = string.Empty;

        [ObservableProperty]
        private string seatNumber = string.Empty;

        [ObservableProperty]
        private bool isBoarded;

        [ObservableProperty]
        private string serviceClass = "Эконом";

        [ObservableProperty]
        private DateTime flightDate = DateTime.Today;

        [ObservableProperty]
        private bool hasBaggage;

        public ObservableCollection<string> ServiceClassOptions { get; } = new()
        {
            "Эконом", "Бизнес", "Первый"
        };

        [RelayCommand]
        public async Task SaveChangesAsync()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(FlightNumber) ||
                string.IsNullOrWhiteSpace(SeatNumber))
            {
                await Shell.Current.DisplayAlert("Ошибка", "Заполните все поля", "OK");
                return;
            }

            _passenger.Name = Name;
            _passenger.FlightNumber = FlightNumber;
            _passenger.SeatNumber = SeatNumber;
            _passenger.IsBoarded = IsBoarded;
            _passenger.ServiceClass = ServiceClass;
            _passenger.FlightDate = FlightDate;
            _passenger.HasBaggage = HasBaggage;

            await App.Database.SavePassengerAsync(_passenger);
            DataUpdater.NotifyDataUpdated();

            await Shell.Current.DisplayAlert("Успешно", "Данные обновлены", "OK");
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task DeletePassengerAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Подтверждение",
                $"Удалить пассажира {_passenger.Name}?",
                "Да", "Нет");

            if (confirm)
            {
                await App.Database.DeletePassengerAsync(_passenger);
                DataUpdater.NotifyDataUpdated();
                await Shell.Current.GoToAsync("..");
            }
        }

        [RelayCommand]
        public async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}