using Hyper.Models;
using Hyper.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class RawMaterialsController : Controller
    {
        private readonly IRawMaterial repo;

        public RawMaterialsController(IRawMaterial repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            var res = repo.GetRawMaterials();
            return View(res);
        }

        public IActionResult Details(int id)
        {
            var res = repo.GetRawMaterialById(id);
            return View(res);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RawMaterial material)
        {
            repo.AddRawMaterial(material);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var res = repo.GetRawMaterialById(id);
            return View(res);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(RawMaterial material)
        {
            repo.UpdateRawMaterial(material);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var res = repo.GetRawMaterialById(id);
            return View(res);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            repo.DeleteRawMaterial(id);
            return RedirectToAction(nameof(Index));
        }
    }
}