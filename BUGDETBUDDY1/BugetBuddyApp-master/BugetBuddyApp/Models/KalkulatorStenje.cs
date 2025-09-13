using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class KalkulatorStednje
    {
        [Key]
        public int KalkulatorStednjeId { get; set; } // Primarni ključ

        public double TrenutniSaldo { get; set; }
        public double CiljaniIznos { get; set; }
        public int BrojMjeseci { get; set; }

        // Rezultat
        public double IznosPoMjesecu { get; set; }
    }
}
