using Hyper.Models;
using Hyper.Repo.Interfaces;
using Hyper.View_Model;
using Microsoft.EntityFrameworkCore;

namespace Hyper.Repo.Impelmantation
{
    public class ProductMaterialRepo : IProductMaterial
    {
        private readonly My_AppContext _context;
        public ProductMaterialRepo(My_AppContext context)
        {
            _context = context;
        }

        public void Add(ProductMaterial productMaterial)
        {
            _context.ProductMaterials.Add(productMaterial);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.ProductMaterials.Find(id);
            if (entity != null)
            {
                _context.ProductMaterials.Remove(entity);
                _context.SaveChanges();
            }
        }

        public List<ProductMaterial> GetAll()
        {
            return _context.ProductMaterials
                .Include(x => x.Product)
                .Include(x => x.RawMaterial)
                .ToList();
        }

        public ProductMaterial GetById(int id)
        {
            return _context.ProductMaterials
               .Include(x => x.Product)
               .Include(x => x.RawMaterial)
               .FirstOrDefault(x => x.Id == id);
        }

        public void Update(ProductMaterialVM productMaterial)
        {
            var exi = _context.ProductMaterials.Find(productMaterial.Id);
            if (exi != null)
            {
                exi.ProductId = productMaterial.ProductId;
                exi.RawMaterialId = productMaterial.RawMaterialId;
                exi.QuantityRequired = productMaterial.QuantityRequired;
            }
            _context.SaveChanges();
        }
    }
}
