using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using FarmerAPI.Repositories.Interface;

namespace FarmerAPI.Repositories.Services
{
    public class FarmerRepository : IFarmerRepository
    {
        private readonly AgriConnectDBContext _context;
        private readonly IPasswordHasher<Farmer> _passwordHasher = new PasswordHasher<Farmer>();

        public FarmerRepository(AgriConnectDBContext context)
        {
            _context = context;
        }
        public Farmer? GetFarmerDetails(string farmerNic, string plainPassword)
        {
            var farmer = _context.FarmerDetails.FirstOrDefault(f => f.FarmerNIC == farmerNic);
            if (farmer == null || string.IsNullOrEmpty(farmer.FarmerPassword))
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(farmer, farmer.FarmerPassword, plainPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                farmer.FarmerPassword = _passwordHasher.HashPassword(farmer, plainPassword);
                _context.SaveChanges();
            }

            return farmer;
        }

        public string AddFarmer(FarmerDto farmers)
        {
            bool farmerExists = _context.FarmerDetails.Any(f => f.FarmerID == farmers.FarmerID);

            if (farmerExists)
            {
                return "FarmerID already exists.";
            }

            var farmer = new Farmer
            {
                FarmerID = farmers.FarmerID,
                FarmerNIC = farmers.FarmerNIC,
                Farmername = farmers.Farmername,
                FarmerPhoneNo = farmers.FarmerPhoneNo
            };

            farmer.FarmerPassword = _passwordHasher.HashPassword(farmer, farmers.FarmerPassword);

            _context.FarmerDetails.Add(farmer);
            _context.SaveChanges();
            return "Farmer added successfully.";
        }

        public string UpdateFarmer(FarmerUpdateDto farmers)
        {
            var existingFarmer = _context.FarmerDetails.FirstOrDefault(f => f.FarmerNIC == farmers.FarmerNIC);
            if (existingFarmer != null)
            {
                existingFarmer.Farmername = farmers.Farmername;
                existingFarmer.FarmerPhoneNo = farmers.FarmerPhoneNo;
                if (!string.IsNullOrEmpty(farmers.FarmerPassword))
                {
                    existingFarmer.FarmerPassword = _passwordHasher.HashPassword(existingFarmer, farmers.FarmerPassword);
                }
                _context.SaveChanges();
                return "Farmer updated successfully.";
            }
            else
            {
                return "Farmer not found.";
            }
        }
    }
}
