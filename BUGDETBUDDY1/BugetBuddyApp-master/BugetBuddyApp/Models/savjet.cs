using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class savjet
    {
        [Key]
        public int savjetId { get; set; }
        public string Savjet { get; set; }

        public savjet() { }
    }
}
