using System.ComponentModel.DataAnnotations;

namespace TpTodo.ViewModels
{
    public class TodoEditeVm
    {

        public string libelle { get; set; }

        public string Description { get; set; }
      
        public DateTime DateLimite { get; set; }
        public string Statut { get; set; }

    }
}
