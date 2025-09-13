using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class kategorija
    {
        [Key]
        public int kategorijaId { get; set; }
        public string Naziv { get; set; }
        public kategorija(){}
}
}
