using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BugetBuddyApp.Models
{
    public class Stavka
    {
        [Key]
        public int StavkaId { get; set; }

        [Required]
        public string Naziv { get; set; }

        public bool Zavrseno { get; set; }

        [ForeignKey("Lista")]
        public int ListaId { get; set; }
        public Lista? Lista { get; set; }
    }
}
