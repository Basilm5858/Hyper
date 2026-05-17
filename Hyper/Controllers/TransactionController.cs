using Hyper.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace Hyper.Controllers
{
    public class TransactionController : Controller
    {
        private readonly My_AppContext _context;

        public TransactionController(My_AppContext context)
        {
            _context = context;
        }

        public IActionResult Index(
     string? search,
     string? type,
     DateTime? date)
        {
            var query = _context.InventoryTransactions
                .Include(t => t.Product)
                .Include(t => t.RawMaterial)
                .AsQueryable();

            // =========================
            // Search
            // =========================

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t =>

                    (t.Product != null &&
                     t.Product.Name.Contains(search))

                    ||

                    (t.RawMaterial != null &&
                     t.RawMaterial.Name.Contains(search))
                );
            }

            // =========================
            // Type Filter
            // =========================

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(t => t.Type == type);
            }

            // =========================
            // Date Filter
            // =========================

            if (date.HasValue)
            {
                query = query.Where(t =>
                    t.TransactionDate.Date == date.Value.Date);
            }

            var data = query
                .OrderByDescending(t => t.TransactionDate)
                .ToList();

            return View(data);
        }
        public IActionResult ExportPDF()
        {
            var data = _context.InventoryTransactions
                .Include(t => t.Product)
                .Include(t => t.RawMaterial)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();

            return new ViewAsPdf("PDFReport", data)
            {
                FileName = "InventoryTransactions.pdf"
            };
        }
    }
}
