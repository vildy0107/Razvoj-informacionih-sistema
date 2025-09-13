using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BugetBuddyApp.Models
{
    public class Lista
    {
        [Key]
        public int ListaId { get; set; }

        [Required]
        public string Naziv { get; set; }

        public ICollection<Stavka> Stavke { get; set; } = new List<Stavka>();
    }
}
