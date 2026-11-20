using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace AgriConnect.Repositories
{
    public interface ISupplierRepository
    {
        List<Supplier> GetSupplierDetails();
        string AddSupplier(SupplierDto suppliers);
        string UpdateSupplier(SupplierUpdateDto suppliers);

    }
}
