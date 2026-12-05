using AgriConnect.Dto;
using AgriConnect.Data.Models;

namespace SupplierAPI.Repositories.Interface
{
    public interface ISupplierRepository
    {
        Supplier? GetSupplierDetails(string supplierNIC, string supplierPassword);
        string AddSupplier(SupplierDto suppliers);
        string UpdateSupplier(SupplierUpdateDto suppliers);

    }
}
