using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class Trend
    {
        [Key]
        public int TrendId { get; set; }  

        public int Godina { get; set; }
        public int Mjesec { get; set; }
        public decimal UkupniTrosak { get; set; }
        public decimal Promjena { get; set; }
        public DateTime Datum => new DateTime(Godina, Mjesec, 1);
    }
}
