using Microsoft.AspNetCore.Mvc;
using TpTodo.Enums;
using System.ComponentModel.DataAnnotations;

namespace TpTodo.Data
{
    public class Todo
    {
        public string libelle { get; set; }
 
        public string Description { get; set; }
       
        public string DateLimite { get; set; }
       
        public State Statut { get; set; }
    }
}
