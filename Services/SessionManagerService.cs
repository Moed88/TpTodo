using System.Collections.Generic;
using System.Text.Json;
using TpTodo.Data;

namespace TpTodo.Services
{
    public class SessionManagerService
    {
        public void Add(List<Todo>list,HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(list);

            context.Session.SetString("todos", chaine);

        }
    }
}
