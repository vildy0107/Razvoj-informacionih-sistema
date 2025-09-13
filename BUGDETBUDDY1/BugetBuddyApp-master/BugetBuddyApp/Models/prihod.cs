using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class prihod
    {
        [Key]
        public int prihodId { get; set; }
        public double Iznos { get; set; }
        public string Opis { get; set; }

        public DateTime DatumPrihoda { get; set; }

        public prihod() { }
    }
}
