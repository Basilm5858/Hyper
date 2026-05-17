using Hyper.View_Model;
using Hyper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hyper.Controllers
{
    public class DashboardController : Controller
    {
        private readonly My_AppContext _context;

        public DashboardController(My_AppContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardVM vm = new DashboardVM();

            vm.TotalProducts =
                _context.Products.Count();

            vm.TotalRawMaterials =
                _context.RawMaterials.Count();

            vm.TotalProductionOrders =
                _context.ProductionOrders.Count();

            vm.TotalTransactions =
                _context.InventoryTransactions.Count();

            vm.LowStockProducts =
                _context.Products
                .Where(p => p.QuantityInStock < 10)
                .ToList();

            vm.LowStockMaterials =
                _context.RawMaterials
                .Where(r => r.QuantityAvailable < 20)
                .ToList();

            vm.RecentTransactions =
                _context.InventoryTransactions
                .Include(t => t.Product)
                .Include(t => t.RawMaterial)
                .OrderByDescending(t => t.TransactionDate)
                .Take(5)
                .ToList();

            return View(vm);
        }
    }
}
