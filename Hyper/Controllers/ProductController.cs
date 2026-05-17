using Hyper.Models;
using Hyper.Repo.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProduct repo;

        public ProductController(IProduct repo)
        {
            this.repo = repo;
        }
        // GET: ProductController
        public ActionResult Index()
        {
            var res = repo.GetAllProducts();
            return View(res);
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var res = repo.GetProductById(id);
            return View(res);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product, IFormFile imageFile)
        {
            if (imageFile != null)
            {
                // اسم فريد للصورة
                string fileName = Guid.NewGuid().ToString()
                                  + Path.GetExtension(imageFile.FileName);

                // مسار الحفظ
                string imagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images",
                    fileName);

                // حفظ الصورة
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                // حفظ الاسم في DB
                product.ImageUrl = fileName;
            }

            repo.AddProduct(product);

            return RedirectToAction(nameof(Index));
        }
        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var res = repo.GetProductById(id);
            return View(res);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product, IFormFile? imageFile)
        {
            var oldProduct = repo.GetProductById(product.Id);

            if (imageFile != null)
            {
                // حذف الصورة القديمة
                if (!string.IsNullOrEmpty(oldProduct.ImageUrl))
                {
                    string oldPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images",
                        oldProduct.ImageUrl);

                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // رفع الصورة الجديدة
                string fileName = Guid.NewGuid().ToString()
                                  + Path.GetExtension(imageFile.FileName);

                string imagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images",
                    fileName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                product.ImageUrl = fileName;
            }
            else
            {
                product.ImageUrl = oldProduct.ImageUrl;
            }

            repo.UpdateProduct(product);

            return RedirectToAction(nameof(Index));
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var res = repo.GetProductById(id);
            return View(res);
        }

        // POST: ProductController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            var product = repo.GetProductById(id);

            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    string imagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images",
                        product.ImageUrl);

                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                repo.DeleteProduct(id);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
