using Hyper.Models;
using Hyper.Repo.Interfaces;

namespace Hyper.Repo.Impelmantation
{
    public class ProductRepo : IProduct
    {
        private readonly My_AppContext _context;
        public ProductRepo(My_AppContext context)
        {
            _context = context;
        }
        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            var res = _context.Products.Find(id);
            if (res != null)
            {
                _context.Products.Remove(res);
                _context.SaveChanges();
            }
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product GetProductById(int id)
        {
            return _context.Products.Find(id);
        }

        public void UpdateProduct(Product product)
        {
            var oldProduct = _context.Products
                .FirstOrDefault(p => p.Id == product.Id);

            if (oldProduct != null)
            {
                oldProduct.Name = product.Name;
                oldProduct.Description = product.Description;
                oldProduct.SellingPrice = product.SellingPrice;
                oldProduct.ProductionCost = product.ProductionCost;
                oldProduct.QuantityInStock = product.QuantityInStock;
                oldProduct.ImageUrl = product.ImageUrl;

                _context.SaveChanges();
            }
        }
    }
}
