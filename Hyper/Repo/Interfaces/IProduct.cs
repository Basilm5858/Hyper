using Hyper.Models;

namespace Hyper.Repo.Interfaces
{
    public interface IProduct
    {
        public List<Product> GetAllProducts();
        public Product GetProductById(int id);
        public void AddProduct(Product product);
        public void UpdateProduct(Product product);
        public void DeleteProduct(int id);
    }
}
