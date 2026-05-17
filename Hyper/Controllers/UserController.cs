using Hyper.Models;
using Hyper.Repo.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser repo;
        public UserController(IUser repo)
        {
            this.repo = repo;
        }
        // GET: UserController
        public ActionResult Index(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                var res = repo.GetUsers();
                return View(res);
            }
            else
            {
                var res = repo.GetUserByName(search);
                return View(res);
            }
              
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var res = repo.GetUserById(id);
            return View(res);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User collection)
        {
            repo.AddUser(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var res = repo.GetUserById(id); 
            return View(res);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, User collection)
        {
            repo.UpdateUser(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var res = repo.GetUserById(id);
            return View(res);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            repo.DeleteUser(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
