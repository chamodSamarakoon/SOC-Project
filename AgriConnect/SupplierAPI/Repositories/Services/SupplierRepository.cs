using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using SupplierAPI.Repositories.Interface;

namespace SupplierAPI.Repositories.Services
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly AgriConnectDBContext _context;
        private readonly IPasswordHasher<Supplier> _passwordHasher = new PasswordHasher<Supplier>();
        public SupplierRepository(AgriConnectDBContext context)
        {
            _context = context;
        }
        public Supplier? GetSupplierDetails(string supplierNIC, string supplierPassword)
        {
            var supplier = _context.SupplierDetails.FirstOrDefault(s => s.SupplierNIC == supplierNIC);
            if (supplier == null || string.IsNullOrEmpty(supplier.SupplierPassword))
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(supplier, supplier.SupplierPassword, supplierPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                supplier.SupplierPassword = _passwordHasher.HashPassword(supplier, supplierPassword);
                _context.SaveChanges();
            }

            return supplier;
        }

        public string AddSupplier(SupplierDto suppliers)
        {
            bool supplierExists = _context.SupplierDetails.Any(s => s.SupplierID == suppliers.SupplierID);

            if (supplierExists)
            {
                return "SupplierID already exists.";
            }


            var supplier = new Supplier
            {
                SupplierID = suppliers.SupplierID,
                SupplierName = suppliers.SupplierName,
                SupplierNIC = suppliers.SupplierNIC,
                SupplierPhoneNo = suppliers.SupplierPhoneNo,
            };
            supplier.SupplierPassword = _passwordHasher.HashPassword(supplier, suppliers.SupplierPassword);
            _context.SupplierDetails.Add(supplier);
            _context.SaveChanges();
            return "Supplier added successfully.";
        }

        public string UpdateSupplier(SupplierUpdateDto suppliers)
        {
            var supplier = _context.SupplierDetails.FirstOrDefault(s => s.SupplierID == suppliers.SupplierID);
            if (supplier == null)
            {
                return "Supplier not found.";
            }

            supplier.SupplierName = suppliers.SupplierName;
            supplier.SupplierNIC = suppliers.SupplierNIC;
            supplier.SupplierPhoneNo = suppliers.SupplierPhoneNo;
            supplier.SupplierPassword = _passwordHasher.HashPassword(supplier, suppliers.SupplierPassword);

            _context.SaveChanges();
            return "Supplier updated successfully.";
        }

    }
}
