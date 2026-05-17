using Hyper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace Hyper.Controllers
{
    public class ReportController : Controller
    {
        private readonly My_AppContext _context;

        public ReportController(My_AppContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        // =========================
        // Inventory Report
        // =========================

        public IActionResult Inventory()
        {
            var products =
                _context.Products.ToList();

            return View(products);
        }
        public IActionResult ExportPDFInventory()
        {
            var products =
                 _context.Products.ToList();

            return new ViewAsPdf("ExportPDFInventory", products)
            {
                FileName = "InventoryReport.pdf"
            };
        }
        // =========================
        // Production Report
        // =========================

        public IActionResult Production()
        {
            var orders = _context.ProductionOrders
                .Include(p => p.Product)
                .ToList();

            return View(orders);
        }
        public IActionResult ExportPDFProduction()
        {
            var orders = _context.ProductionOrders
                .Include(p => p.Product)
                .ToList();


            return new ViewAsPdf("ExportPDFProduction", orders)
            {
                FileName = "OrdersReport.pdf"
            };
        }
        // =========================
        // Transactions Report
        // =========================

        public IActionResult Transactions()
        {
            var data = _context.InventoryTransactions
                .Include(t => t.Product)
                .Include(t => t.RawMaterial)
                .ToList();

            return View(data);
        }
        

        // =========================
        // Low Stock Report
        // =========================

        public IActionResult LowStock()
        {
            var products = _context.Products
                .Where(p => p.QuantityInStock < 10)
                .ToList();

            return View(products);
        }
       
    }
}
