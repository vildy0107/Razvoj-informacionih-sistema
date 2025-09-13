using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BugetBuddyApp.Models
{
    public class budzet
    {
        [Key]
        public int budzetId { get; set; }

        public int? kategorijaId { get; set; }

        [ForeignKey("kategorijaId")]
        [ValidateNever]
        public kategorija Kategorija { get; set; }

        public double Limit { get; set; }

        public double Potroseno { get; set; }

        public budzet() { }
    }
}
