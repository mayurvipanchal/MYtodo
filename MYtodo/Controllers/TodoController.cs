using Microsoft.AspNetCore.Mvc;
using MYtodo.Models;
using MYtodo.Repos;

namespace MYtodo.Controllers
{
    public class TodoController : Controller
    {
        private readonly ITodoRepos _repos;
        public TodoController(ITodoRepos repos)
        {
            _repos =repos;
        }
        public IActionResult Index()
        {
            var todos=_repos.GetAll();
            return View(todos);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoItem todo) 
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
            {
                ModelState.AddModelError("Title", "Titel is Requerde.");
            }
            if (ModelState.IsValid)
            {
                _repos.Add(todo);
                TempData["SuccessMessage"] = "Todo Item created Successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }
        public IActionResult Edit(int id)
        {
            var todo = _repos.GetById(id);
            if (todo == null) 
            {
                return NotFound();
            }
            return View(todo);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TodoItem todo)
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
            {
                ModelState.AddModelError("Title", "Titel is Requerde.");
            }
            if (ModelState.IsValid)
            {
                _repos.Update(todo);
                TempData["SuccessMessage"] = "Todo Item created Successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }
        public IActionResult Delete(int id)
        {
            var todo = _repos.GetById(id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var todo = _repos.GetById(id);
            if (todo == null)
            {
                return NotFound();
            }
            _repos.Delete(id);
            TempData["SuccessMessage"] = "Todo Item created Successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
