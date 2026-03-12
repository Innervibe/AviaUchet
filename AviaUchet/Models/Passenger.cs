using SQLite;

namespace AviaUchet.Models
{
    public class Passenger
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string FlightNumber { get; set; } = string.Empty;

        public string SeatNumber { get; set; } = string.Empty;

        public bool IsBoarded { get; set; }

        public string ServiceClass { get; set; } = "������";


        public DateTime FlightDate { get; set; } = DateTime.Today;


        public bool HasBaggage { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}