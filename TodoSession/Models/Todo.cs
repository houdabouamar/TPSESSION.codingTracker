using System.ComponentModel.DataAnnotations;
using TodoSession.Enum;
namespace TodoSession.Models
{
    public class Todo
    {
        [Required(ErrorMessage ="LE LIBELLE EST OBLIGATOIRE")]
        public string libelle { get; set; }
        [Required]

        public string description { get; set; }
        [DataType(DataType.Date)]
        public DateTime datelimite { get; set; }
        [Required]

        public State statut { get; set; }
        public Guid Id { get; set; }


        // NOUVEAU : Constructeur pour générer automatiquement l'ID
        public Todo()
        {
            Id = Guid.NewGuid();
        }
    }
}