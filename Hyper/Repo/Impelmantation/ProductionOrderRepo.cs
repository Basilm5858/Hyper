using Hyper.Models;
using Hyper.Repo.Interfaces;
using Hyper.View_Model;
using Microsoft.EntityFrameworkCore;

namespace Hyper.Repo.Impelmantation
{
    public class ProductionOrderRepo : IProductionOrder
    {
        private readonly My_AppContext _context;

        public ProductionOrderRepo(My_AppContext context)
        {
            _context = context;
        }

        public List<ProductionOrder> GetProductionOrders()
        {
            return _context.ProductionOrders
                .Include(p => p.Product)
                .ToList();
        }

        public ProductionOrder GetProductionOrderById(int id)
        {
            return _context.ProductionOrders
                .Include(p => p.Product)
                .FirstOrDefault(p => p.Id == id);
        }

        public void AddProductionOrder(ProductionOrder order)
        {
            _context.ProductionOrders.Add(order);

            _context.SaveChanges();
        }

        public void UpdateProductionOrder(ProductionOrderVM order)
        {
            var res = _context.ProductionOrders.Find(order.Id);

            if (res != null)
            {
                res.ProductId = order.ProductId;
                res.QuantityToProduce = order.QuantityToProduce;
                res.Status = order.Status;
                res.StartDate = order.StartDate;
                res.EndDate = order.EndDate;
                res.Notes = order.Notes;
            }
            _context.SaveChanges();
        }

        public void DeleteProductionOrder(int id)
        {
            var order = GetProductionOrderById(id);

            if (order != null)
            {
                _context.ProductionOrders.Remove(order);

                _context.SaveChanges();
            }
        }
        public void StartProduction(int orderId)
        {
            // =========================
            // Get Order
            // =========================

            var order = _context.ProductionOrders
                .Include(o => o.Product)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
            {
                throw new Exception("Production Order Not Found");
            }

            // =========================
            // Get Product Formula
            // =========================

            var formulas = _context.ProductMaterials
                .Include(pm => pm.RawMaterial)
                .Where(pm => pm.ProductId == order.ProductId)
                .ToList();

            if (!formulas.Any())
            {
                throw new Exception("No Formula Found For This Product");
            }

            // =========================
            // Check Materials Availability
            // =========================

            foreach (var item in formulas)
            {
                var neededQuantity = item.QuantityRequired * order.QuantityToProduce;

                if (item.RawMaterial.QuantityAvailable < neededQuantity)
                {
                    throw new Exception(
                        $"Not enough stock for: {item.RawMaterial.Name}");
                }
            }

            // =========================
            // Deduct Materials
            // =========================

            foreach (var item in formulas)
            {
                var neededQuantity = item.QuantityRequired * order.QuantityToProduce;

                item.RawMaterial.QuantityAvailable -= neededQuantity;

                // =========================
                // Inventory Transaction
                // =========================

                InventoryTransaction transaction =
                    new InventoryTransaction()
                    {
                        RawMaterialId = item.RawMaterialId,
                        Quantity = neededQuantity,
                        Type = "ProductionOut",
                        Notes = $"Used in Production Order #{order.Id}",
                        TransactionDate = DateTime.Now
                    };

                _context.InventoryTransactions.Add(transaction);
            }

            // =========================
            // Increase Product Stock
            // =========================

            order.Product.QuantityInStock +=
                order.QuantityToProduce;

            // =========================
            // Product Transaction
            // =========================

            InventoryTransaction productTransaction =
                new InventoryTransaction()
                {
                    ProductId = order.ProductId,
                    Quantity = order.QuantityToProduce,
                    Type = "ProductionIn",
                    Notes = $"Produced from Order #{order.Id}",
                    TransactionDate = DateTime.Now
                };

            _context.InventoryTransactions.Add(productTransaction);

            order.Status = "Completed";

            order.EndDate = DateTime.Now;

            _context.SaveChanges();
        }
    }
}
