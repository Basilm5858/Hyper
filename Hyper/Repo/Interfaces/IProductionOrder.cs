using Hyper.Models;
using Hyper.View_Model;

namespace Hyper.Repo.Interfaces
{
    public interface IProductionOrder
    {
        List<ProductionOrder> GetProductionOrders();

        ProductionOrder GetProductionOrderById(int id);

        void AddProductionOrder(ProductionOrder order);

        void UpdateProductionOrder(ProductionOrderVM order);

        void DeleteProductionOrder(int id);
        void StartProduction(int orderId);

    }
}
