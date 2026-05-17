using Hyper.Models;

namespace Hyper.Repo.Interfaces
{
    public interface IRawMaterial
    {
        List<RawMaterial> GetRawMaterials();

        RawMaterial GetRawMaterialById(int id);

        void AddRawMaterial(RawMaterial material);

        void UpdateRawMaterial(RawMaterial material);

        void DeleteRawMaterial(int id);
    }
}
