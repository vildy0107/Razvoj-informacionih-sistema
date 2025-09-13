using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BugetBuddyApp.Models;
using Microsoft.EntityFrameworkCore;
namespace BugetBuddyApp.Models
{
    public class Trosak
    {
        [Key]
        public int TrosakId { get; set; }

        public double Iznos { get; set; }

        public string Opis { get; set; }

        public DateTime DatumTroska { get; set; }

        // Strani ključ
        [Display(Name = "Kategorija")]
        public int kategorijaId { get; set; }

        [ForeignKey("kategorijaId")]
        public kategorija? Kategorija { get; set; }

        public Trosak() { }
    }
}
