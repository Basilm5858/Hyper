using Hyper.Models;
using Hyper.Repo.Interfaces;
using Hyper.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ProductMaterialController : Controller
    {
        private readonly IProductMaterial productMaterial;
        private readonly IProduct product;
        private readonly IRawMaterial rawMaterial;
        public ProductMaterialController(IProductMaterial productMaterial, IProduct product, IRawMaterial rawMaterial)
        {
            this.productMaterial = productMaterial;
            this.product = product;
            this.rawMaterial = rawMaterial;
        }
        // GET: ProductMaterialController
        public ActionResult Index()
        {
            var data = productMaterial.GetAll();
            return View(data);
        }

        // GET: ProductMaterialController/Details/5
        public ActionResult Details(int id)
        {
            var data = productMaterial.GetById(id);
            return View(data);
        }

        // GET: ProductMaterialController/Create
        public ActionResult Create()
        {
            var res = new ProductMaterialVM
            {
                Products = product.GetAllProducts(),
                RawMaterials = rawMaterial.GetRawMaterials()
            };
            return View(res);
        }

        // POST: ProductMaterialController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductMaterialVM collection)
        {
            var data = new ProductMaterial
            {
                ProductId = collection.ProductId,
                RawMaterialId = collection.RawMaterialId,
                QuantityRequired = collection.QuantityRequired,
                Id = collection.Id
            };
            productMaterial.Add(data);
            return RedirectToAction(nameof(Index));
        }

        // GET: ProductMaterialController/Edit/5
        public ActionResult Edit(int id)
        {
            var res = productMaterial.GetById(id);
            var data = new ProductMaterialVM
            {
                Products = product.GetAllProducts(),
                RawMaterials = rawMaterial.GetRawMaterials(),
                Id = res.Id,
                ProductId = res.ProductId,
                QuantityRequired = res.QuantityRequired,
                RawMaterialId = res.RawMaterialId

            };
            return View(data);
        }

        // POST: ProductMaterialController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductMaterialVM collection)
        {
            productMaterial.Update(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: ProductMaterialController/Delete/5
        public ActionResult Delete(int id)
        {
            var res = productMaterial.GetById(id);
            return View(res);
        }

        // POST: ProductMaterialController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            productMaterial.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
