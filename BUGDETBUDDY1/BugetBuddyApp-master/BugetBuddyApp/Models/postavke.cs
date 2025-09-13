using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class postavke
    {
        [Key]
        public int postavkeId { get; set; }
        public double valuta { get; set; }

        public postavke() { }
    }
}
