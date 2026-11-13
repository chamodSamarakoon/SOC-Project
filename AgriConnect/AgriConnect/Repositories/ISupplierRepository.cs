using AgriConnect.Models;
using AgriConnect.Dto;

namespace AgriConnect.Repositories
{
    public interface ISupplierRepository
    {
        List<Supplier> GetSupplierDetails();
        string AddSupplier(SupplierDto suppliers);
        string UpdateSupplier(SupplierUpdateDto suppliers);

    }
}
