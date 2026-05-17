using Hyper.Models;
using Hyper.View_Model;

namespace Hyper.Repo.Interfaces
{
    public interface IProductMaterial
    {
        List<ProductMaterial> GetAll();
        ProductMaterial GetById(int id);
        void Add(ProductMaterial productMaterial);
        void Update(ProductMaterialVM productMaterial);
        void Delete(int id);
    }
}
