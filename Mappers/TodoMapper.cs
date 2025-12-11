using TpTodo.Data;
using TpTodo.ViewModels;
namespace TpTodo.Mappers


{
    public class TodoMapper
    {
       public Todo GetTodoFromTodoAddVm(TodoAddVm vm)
        {
            {
                Todo todo = new Todo();

                todo.libelle = vm.libelle;
                todo.DateLimite = vm.DateLimite;
                todo.Statut = vm.Statut;
                todo.Description = vm.Description;

                return todo;
            }

        }

    }
}
