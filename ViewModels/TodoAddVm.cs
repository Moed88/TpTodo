using System.ComponentModel.DataAnnotations;
using TpTodo.Enums;

namespace TpTodo.ViewModels
{
    public class TodoAddVm
    {
        [Required]
        public string libelle { get; set; }
        [Required]

        public string Description { get; set; }
        [DataType(DataType.Date)]
        public string DateLimite { get; set; }
        [Required]
        public State Statut { get; set; }
    }
}
