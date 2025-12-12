using System.ComponentModel.DataAnnotations;
using TodoSession.Enum;

namespace TodoSession.ViewModels
{
    public class TodoAddVM
    {
        [Required(ErrorMessage = "LE LIBELLE EST OBLIGATOIRE")]
        public string libelle { get; set; }
        [Required]

        public string description { get; set; }
        [DataType(DataType.Date)]
        public DateTime datelimite { get; set; }
        [Required]

        public State statut { get; set; }
   
    }
}
