using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AviaUchet.Models;
using AviaUchet.Services;
using System.Collections.ObjectModel;

namespace AviaUchet.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        private List<Passenger> _allPassengers = new();

        [ObservableProperty]
        private ObservableCollection<Passenger> passengers = new();

        [ObservableProperty]
        private bool isLoading;

        #region Поиск

        private string _searchPassengerString = string.Empty;
        public string SearchPassengerString
        {
            get => _searchPassengerString;
            set
            {
                _searchPassengerString = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        #endregion

        #region Фильтр по статусу посадки

        private bool? _isCompleteFilter = null;
        public bool? IsCompleteFilter
        {
            get => _isCompleteFilter;
            set
            {
                _isCompleteFilter = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        #endregion

        #region Фильтр по классу обслуживания

        private string _selectedServiceClass = "Все";
        public string SelectedServiceClass
        {
            get => _selectedServiceClass;
            set
            {
                _selectedServiceClass = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public ObservableCollection<string> ServiceClassOptions { get; } = new()
        {
            "Все", "Эконом", "Бизнес", "Первый"
        };

        #endregion

        #region Фильтр по багажу

        private string _baggageFilter = "Все";
        public string BaggageFilter
        {
            get => _baggageFilter;
            set
            {
                _baggageFilter = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public ObservableCollection<string> BaggageOptions { get; } = new()
        {
            "Все", "С багажом", "Без багажа"
        };

        #endregion

        #region Фильтр по дате

        private DateTime? _filterDateFrom = null;
        public DateTime? FilterDateFrom
        {
            get => _filterDateFrom;
            set
            {
                _filterDateFrom = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        private DateTime? _filterDateTo = null;
        public DateTime? FilterDateTo
        {
            get => _filterDateTo;
            set
            {
                _filterDateTo = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        // Для DatePicker нужны не-nullable свойства
        public DateTime FilterDateFromValue
        {
            get => _filterDateFrom ?? DateTime.Today.AddMonths(-1);
            set
            {
                FilterDateFrom = value;
                OnPropertyChanged();
            }
        }

        public DateTime FilterDateToValue
        {
            get => _filterDateTo ?? DateTime.Today.AddMonths(1);
            set
            {
                FilterDateTo = value;
                OnPropertyChanged();
            }
        }

        private bool _isDateFilterEnabled;
        public bool IsDateFilterEnabled
        {
            get => _isDateFilterEnabled;
            set
            {
                _isDateFilterEnabled = value;
                OnPropertyChanged();
                if (!value)
                {
                    _filterDateFrom = null;
                    _filterDateTo = null;
                    OnPropertyChanged(nameof(FilterDateFrom));
                    OnPropertyChanged(nameof(FilterDateTo));
                }
                ApplyFilters();
            }
        }

        #endregion

        #region Сортировка

        private string _selectedSortOption = "По имени (А-Я)";
        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                _selectedSortOption = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public ObservableCollection<string> SortOptions { get; } = new()
        {
            "По имени (А-Я)",
            "По имени (Я-А)",
            "По рейсу",
            "По дате (сначала новые)",
            "По дате (сначала старые)",
            "По месту"
        };

        #endregion

        #region Управление фильтрами

        private bool _isUsingFilter = false;
        public bool IsUsingFilter
        {
            get => _isUsingFilter;
            set
            {
                _isUsingFilter = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEnabledForFilters));

                if (!value)
                {
                    ResetFilters();
                }
            }
        }

        public bool IsEnabledForFilters => IsUsingFilter;

        /// <summary>
        /// Статистика: всего пассажиров.
        /// </summary>
        [ObservableProperty]
        private int totalCount;

        /// <summary>
        /// Статистика: на борту.
        /// </summary>
        [ObservableProperty]
        private int boardedCount;

        /// <summary>
        /// Статистика: ожидают.
        /// </summary>
        [ObservableProperty]
        private int waitingCount;

        #endregion

        public MainPageViewModel()
        {
            DataUpdater.OnDataUpdated += async () => await LoadPassengersAsync();
        }

        [RelayCommand]
        public async Task LoadPassengersAsync()
        {
            IsLoading = true;

            _allPassengers = await App.Database.GetPassengersAsync();
            UpdateStatistics();
            ApplyFilters();

            IsLoading = false;
        }

        private void UpdateStatistics()
        {
            TotalCount = _allPassengers.Count;
            BoardedCount = _allPassengers.Count(p => p.IsBoarded);
            WaitingCount = _allPassengers.Count(p => !p.IsBoarded);
        }

        private void ApplyFilters()
        {
            var filtered = _allPassengers.AsEnumerable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchPassengerString))
            {
                var searchLower = SearchPassengerString.ToLower();
                filtered = filtered.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    p.FlightNumber.ToLower().Contains(searchLower) ||
                    p.SeatNumber.ToLower().Contains(searchLower));
            }

            // Фильтр по статусу
            if (IsUsingFilter && IsCompleteFilter.HasValue)
            {
                filtered = filtered.Where(p => p.IsBoarded == IsCompleteFilter.Value);
            }

            // Фильтр по классу
            if (IsUsingFilter && SelectedServiceClass != "Все")
            {
                filtered = filtered.Where(p => p.ServiceClass == SelectedServiceClass);
            }

            // Фильтр по багажу
            if (IsUsingFilter && BaggageFilter != "Все")
            {
                bool hasBaggage = BaggageFilter == "С багажом";
                filtered = filtered.Where(p => p.HasBaggage == hasBaggage);
            }

            // Фильтр по дате
            if (IsUsingFilter && IsDateFilterEnabled)
            {
                if (_filterDateFrom.HasValue)
                    filtered = filtered.Where(p => p.FlightDate.Date >= _filterDateFrom.Value.Date);
                if (_filterDateTo.HasValue)
                    filtered = filtered.Where(p => p.FlightDate.Date <= _filterDateTo.Value.Date);
            }

            // Сортировка
            filtered = SelectedSortOption switch
            {
                "По имени (А-Я)" => filtered.OrderBy(p => p.Name),
                "По имени (Я-А)" => filtered.OrderByDescending(p => p.Name),
                "По рейсу" => filtered.OrderBy(p => p.FlightNumber),
                "По дате (сначала новые)" => filtered.OrderByDescending(p => p.FlightDate),
                "По дате (сначала старые)" => filtered.OrderBy(p => p.FlightDate),
                "По месту" => filtered.OrderBy(p => p.SeatNumber),
                _ => filtered.OrderBy(p => p.Name)
            };

            Passengers.Clear();
            foreach (var passenger in filtered)
            {
                Passengers.Add(passenger);
            }
        }

        [RelayCommand]
        public void ResetFilters()
        {
            _searchPassengerString = string.Empty;
            OnPropertyChanged(nameof(SearchPassengerString));

            _isCompleteFilter = null;
            OnPropertyChanged(nameof(IsCompleteFilter));

            _selectedServiceClass = "Все";
            OnPropertyChanged(nameof(SelectedServiceClass));

            _baggageFilter = "Все";
            OnPropertyChanged(nameof(BaggageFilter));

            _isDateFilterEnabled = false;
            OnPropertyChanged(nameof(IsDateFilterEnabled));

            _filterDateFrom = null;
            _filterDateTo = null;
            OnPropertyChanged(nameof(FilterDateFrom));
            OnPropertyChanged(nameof(FilterDateTo));

            _selectedSortOption = "По имени (А-Я)";
            OnPropertyChanged(nameof(SelectedSortOption));

            ApplyFilters();
        }

        [RelayCommand]
        public void FilterAll() => IsCompleteFilter = null;

        [RelayCommand]
        public void FilterBoarded() => IsCompleteFilter = true;

        [RelayCommand]
        public void FilterNotBoarded() => IsCompleteFilter = false;

        [RelayCommand]
        public async Task UpdateBoardingStatusAsync(Passenger passenger)
        {
            await App.Database.SavePassengerAsync(passenger);
            UpdateStatistics();
        }

        [RelayCommand]
        public async Task EditPassengerAsync(Passenger passenger)
        {
            if (passenger == null)
                return;

            await Shell.Current.GoToAsync(nameof(Views.ChangePassengerPage), new Dictionary<string, object>
            {
                { "Passenger", passenger }
            });
        }

        [RelayCommand]
        public async Task DeletePassengerAsync(Passenger passenger)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Удаление",
                $"Удалить пассажира {passenger.Name}?",
                "Да", "Нет");

            if (confirm)
            {
                await App.Database.DeletePassengerAsync(passenger);
                _allPassengers.Remove(passenger);
                Passengers.Remove(passenger);
                UpdateStatistics();
            }
        }
    }
}