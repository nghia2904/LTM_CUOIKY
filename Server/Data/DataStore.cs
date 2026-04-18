using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Shared.Models;

namespace Server.Data
{
    public class DataStore
    {
        private readonly string _path;

        public DataStore(string path = "data.json")
        {
            _path = path;
        }

        public List<Booking> LoadBookings()
        {
            if (!File.Exists(_path)) return new List<Booking>();
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<Booking>>(json)
                   ?? new List<Booking>();
        }

        public void SaveBookings(List<Booking> bookings)
        {
            var json = JsonSerializer.Serialize(bookings,
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json);
        }
    }
}