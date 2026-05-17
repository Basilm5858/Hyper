using Hyper.Models;
using Hyper.Repo.Interfaces;
using Hyper.View_Model;
using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ProductionOrderController : Controller
    {
        private readonly IProductionOrder repo;
        private readonly IProduct product;
        private readonly My_AppContext context;

        public ProductionOrderController(
            IProductionOrder repo,
            My_AppContext context,
            IProduct product)
        {
            this.repo = repo;
            this.context = context;
            this.product = product;
        }

        // =========================
        // INDEX
        // =========================

        public IActionResult Index()
        {
            var data = repo.GetProductionOrders();

            return View(data);
        }

        // =========================
        // DETAILS
        // =========================

        public IActionResult Details(int id)
        {
            var order = repo.GetProductionOrderById(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // =========================
        // CREATE GET
        // =========================

        public IActionResult Create()
        {
            ProductionOrderVM vm = new ProductionOrderVM()
            {
                Products = product.GetAllProducts()
            };

            return View(vm);
        }

        // =========================
        // CREATE POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductionOrderVM vm)
        {

            ProductionOrder order = new ProductionOrder()
            {
                ProductId = vm.ProductId,
                QuantityToProduce = vm.QuantityToProduce,
                Status = vm.Status,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                Notes = vm.Notes,
                Id = vm.Id
            };

            repo.AddProductionOrder(order);

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EDIT GET
        // =========================

        public IActionResult Edit(int id)
        {
            var order = repo.GetProductionOrderById(id);

            if (order == null)
            {
                return NotFound();
            }

            ProductionOrderVM vm = new ProductionOrderVM()
            {
                Id = order.Id,
                ProductId = order.ProductId,
                QuantityToProduce = order.QuantityToProduce,
                Status = order.Status,
                StartDate = order.StartDate,
                EndDate = order.EndDate,
                Notes = order.Notes,

                Products = product.GetAllProducts()
            };

            return View(vm);
        }

        // =========================
        // EDIT POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductionOrderVM vm)
        {
            repo.UpdateProductionOrder(vm);
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DELETE GET
        // =========================

        public IActionResult Delete(int id)
        {
            var order = repo.GetProductionOrderById(id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // =========================
        // DELETE POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            repo.DeleteProductionOrder(id);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult StartProduction(int id)
        {
            try
            {
                repo.StartProduction(id);

                TempData["Success"] =
                    "Production Completed Successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
