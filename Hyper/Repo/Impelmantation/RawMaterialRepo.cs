using Hyper.Models;
using Hyper.Repo.Interfaces;

namespace Hyper.Repo.Impelmantation
{
    public class RawMaterialRepo : IRawMaterial
    {
        private readonly My_AppContext _context;

        public RawMaterialRepo(My_AppContext context)
        {
            _context = context;
        }

        public List<RawMaterial> GetRawMaterials()
        {
            return _context.RawMaterials.ToList();
        }

        public RawMaterial GetRawMaterialById(int id)
        {
            return _context.RawMaterials
                .FirstOrDefault(r => r.Id == id);
        }

        public void AddRawMaterial(RawMaterial material)
        {
            _context.RawMaterials.Add(material);
            _context.SaveChanges();
        }

        public void UpdateRawMaterial(RawMaterial material)
        {
            var oldMaterial = _context.RawMaterials
                .FirstOrDefault(r => r.Id == material.Id);

            if (oldMaterial != null)
            {
                oldMaterial.Name = material.Name;
                oldMaterial.Unit = material.Unit;
                oldMaterial.QuantityAvailable = material.QuantityAvailable;
                oldMaterial.UnitPrice = material.UnitPrice;
                _context.SaveChanges();
            }
        }

        public void DeleteRawMaterial(int id)
        {
            var material = GetRawMaterialById(id);

            if (material != null)
            {
                _context.RawMaterials.Remove(material);
                _context.SaveChanges();
            }
        }

    }
}