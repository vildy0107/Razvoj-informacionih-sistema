using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BugetBuddyApp.Models
{
    public class PlaniraniTrosak
    {
        [Key]
        public int PlaniraniTrosakId { get; set; }

        [Required]
        public double Iznos { get; set; }

        public string Opis { get; set; }

        [DataType(DataType.Date)]
        public DateTime DatumTroska { get; set; }

        // Strani ključ na kategoriju
        public int? kategorijaId { get; set; }

        [ForeignKey("kategorijaId")]
        public kategorija? Kategorija { get; set; }
    }
}
