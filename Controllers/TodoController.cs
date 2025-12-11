
using Microsoft.AspNetCore.Mvc;
using TpTodo.ViewModels;
using TpTodo.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TpTodo.Services;
using TonNamespace.Filters;

namespace TpTodo.Controllers
{
    [AuthFilter]
    [ThemeFilter]
    public class TodoController : Controller
    {
        public IActionResult Index()
        {
            List<Todo> list = new List<Todo>();

            if (HttpContext.Session.GetString("todos") != null)
            {
                list = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todos"));
            }

            return View(list);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View();

            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();

            }
            else
            {
                list = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todos"));
            }
            Todo todo = new Todo();
            todo.libelle = vm.libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite;
            todo.Statut = vm.Statut;

            list.Add(todo);

            SessionManagerService session = new SessionManagerService();
            session.Add(list, HttpContext);
            return RedirectToAction("Index");


        }

        [HttpPost]
        public IActionResult Delete(int index)
        {
            if (HttpContext.Session.GetString("todos") != null)
            {
                var list = JsonSerializer.Deserialize<List<Todo>>(HttpContext.Session.GetString("todos"));

                if (index >= 0 && index < list.Count)
                {
                    list.RemoveAt(index);

                    SessionManagerService session = new SessionManagerService();
                    session.Add(list, HttpContext);
                }
            }

            return RedirectToAction("Index");
        }
    }
}