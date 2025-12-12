using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop.Implementation;
using System.Collections.Generic;
using System.Text.Json;
using TodoSession.Filters;
using TodoSession.Mappers;
using TodoSession.Models;
using TodoSession.Services;
using TodoSession.ViewModels;

namespace TodoSession.Controllers
{

    [AuthFiltre]
    [ThemeFilter]
    [LogFilter]
    public class TodoController : Controller
    {
        ISessionManager session;

        public TodoController(ISessionManager session)
        {
            this.session = session;
        }

        // Ajouter (list) en paramètre de View()
        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);

            ViewBag.count = list.Count;
            ViewBag.theme = HttpContext.Items["theme"];

            return View(list);
        }


        public IActionResult Add()
        {
            return View (); 
        }

        [HttpPost]
        public IActionResult Add(TodoAddVM VM)
        {
            if (!ModelState.IsValid)
                return View();

            var list = session.Get<List<Todo>>("todos", HttpContext);
            list.Add(TodoMapper.GetTodoFromTodoAddVM(VM));

            session.Add("todos", list,HttpContext);

            return RedirectToAction(nameof(Index));
        }



        // EDIT GET - Afficher le formulaire de modification
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            Todo todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                TempData["Error"] = "TODO introuvable";
                return RedirectToAction(nameof(Index));
            }

            TodoEditVM vm = TodoMapper.GetTodoEditVMFromTodo(todo);
            return View(vm);
        }

        // EDIT POST - Enregistrer les modifications
        [HttpPost]
        public IActionResult Edit(TodoEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            Todo todo = list.FirstOrDefault(t => t.Id == vm.Id);

            if (todo == null)
            {
                TempData["Error"] = "TODO introuvable";
                return RedirectToAction(nameof(Index));
            }

            TodoMapper.UpdateTodoFromEditVM(todo, vm);
            session.Add("todos", list, HttpContext);

            TempData["Success"] = "TODO modifié avec succès";
            return RedirectToAction(nameof(Index));
        }


        // DELETE 
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            // Récupérer la liste via le service (injection de dépendance)
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);

            // Rechercher le TODO à supprimer
            Todo todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return Json(new { success = false, message = "TODO introuvable" });
            }

            // Supprimer de la liste
            list.Remove(todo);

            // Sauvegarder via le service (injection de dépendance)
            session.Add("todos", list, HttpContext);

            return Json(new { success = true, message = "TODO supprimé avec succès" });
        }

    }
}
