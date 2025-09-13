using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class Izvjestaj
    {
        [Key]
        public int IzvjestajId { get; set; } 
        public int Godina { get; set; }
        public int Mjesec { get; set; }

        public double UkupniPrihod { get; set; }
        public double UkupniTrosak { get; set; }
        public double Saldo => UkupniPrihod - UkupniTrosak;
    }
}
