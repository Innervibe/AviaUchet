using AviaUchet.Models;
using SQLite;

namespace AviaUchet.Services
{
    public class DataBaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DataBaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Passenger>().Wait();
        }
        public Task<List<Passenger>> GetPassengersAsync()
        {
            return _database.Table<Passenger>().ToListAsync();
        }

        /// <summary>
        /// Получает список пассажиров по номеру рейса.
        /// </summary>
        public Task<List<Passenger>> GetPassengersByFlightAsync(string flightNumber)
        {
            return _database.Table<Passenger>()
                .Where(p => p.FlightNumber == flightNumber)
                .ToListAsync();
        }

        /// <summary>
        /// Сохраняет пассажира (добавляет нового или обновляет существующего).
        /// </summary>
        public Task<int> SavePassengerAsync(Passenger passenger)
        {
            if (passenger.Id != 0)
                return _database.UpdateAsync(passenger);
            else
                return _database.InsertAsync(passenger);
        }

        /// <summary>
        /// Обновляет данные пассажира из базы данных.
        /// </summary>
        public Task<int> UpdatePassengerAsync(Passenger passenger)
        {
            return _database.UpdateAsync(passenger);
        }

        /// <summary>
        /// Удаляет пассажира из базы данных.
        /// </summary>
        public Task<int> DeletePassengerAsync(Passenger passenger)
        {
            return _database.DeleteAsync(passenger);
        }
    }
}