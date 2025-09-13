using System;
using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class Cilj
    {
        [Key]
        public int CiljId { get; set; }

        [Required]
        [StringLength(100)]
        public string Naziv { get; set; }

        [Required]
        public double Iznos { get; set; } // Ciljani iznos

        public double TrenutniNapredak { get; set; } // Automatski se računa

        [DataType(DataType.Date)]
        public DateTime? DatumRoka { get; set; }
    }
}
