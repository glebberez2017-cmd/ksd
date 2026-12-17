using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;

namespace Ksd.BLL.Services
{
    public class NominatimDistanceService : IDistanceService
    {
        private readonly HttpClient _http = new();

        public NominatimDistanceService() {
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("KsdStudentApp/1.0");
        }

        public decimal? GetDistanceKm(string from, string to)
        {
            var start = Find(from);
            var finish = Find(to);
            if(start==null || finish==null) return null;

            return Math.Round((decimal)Haversine(start.Value, finish.Value),1);
        }

        private (double Lat, double Lon)? Find(string address)
        {
            var url = "https://nominatim.openstreetmap.org/search?format=json&limit=1&q="+Uri.EscapeDataString(address);
            var json=_http.GetStringAsync(url).ConfigureAwait(false).GetAwaiter().GetResult();

            using var doc = JsonDocument.Parse(json);
            if(doc.RootElement.GetArrayLength()==0) return null;

            var item = doc.RootElement[0];
            var lat=double.Parse(item.GetProperty("lat").GetString()!, CultureInfo.InvariantCulture);
            var lon = double.Parse(item.GetProperty("lon").GetString()!, CultureInfo.InvariantCulture);
            return (lat, lon);

        }

        private static double Haversine((double Lat, double Lon) a,(double Lat, double Lon) b)
        {
            const double earth = 6371;
            double dLat = Rad(b.Lat - a.Lat);
            double dLon = Rad(b.Lon - a.Lon);
            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(Rad(a.Lat)) * Math.Cos(Rad(b.Lat))* Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return 2 * earth * Math.Asin(Math.Min(1, Math.Sqrt(h)));
        }
        private static double Rad(double degrees) => degrees * Math.PI / 180;
    }
}
