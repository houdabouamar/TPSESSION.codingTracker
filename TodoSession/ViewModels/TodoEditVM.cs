using System;
using System.ComponentModel.DataAnnotations;
using TodoSession.Enum;

namespace TodoSession.ViewModels
{
    public class TodoEditVM
    {
       
        public Guid Id { get; set; }   // ID obligatoire
        public string libelle { get; set; }

        public string description { get; set; }
        
        public DateTime datelimite { get; set; }

        public State statut { get; set; }
    }
}
