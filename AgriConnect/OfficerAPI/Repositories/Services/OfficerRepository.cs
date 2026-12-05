using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using OfficerAPI.Repositories.Interface;

namespace OfficerAPI.Repositories.Services
{
    public class OfficerRepository : IOfficerRepository
    {
        private readonly AgriConnectDBContext _context;
        private readonly IPasswordHasher<Officer> _passwordHasher = new PasswordHasher<Officer>();
        public OfficerRepository(AgriConnectDBContext context)
        {
            _context = context;
        }

        public Officer? GetOfficerDetails(string officerNic, string plainPassword)
        {
            var officer = _context.OfficerDetails.FirstOrDefault(o => o.OfficerNIC == officerNic);
            if (officer == null || string.IsNullOrEmpty(officer.OfficerPassword))
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(officer, officer.OfficerPassword, plainPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                officer.OfficerPassword = _passwordHasher.HashPassword(officer, plainPassword);
                _context.SaveChanges();
            }

            return officer;
        }

        public string AddOfficer(OfficerDto officers)
        {
            bool officerExists = _context.OfficerDetails.Any(o => o.OfficerID == officers.OfficerID);
            if (officerExists)
            {
                return "OfficerID already exists.";
            }
            var officer = new Officer
            {
                OfficerID = officers.OfficerID,
                OfficerName = officers.OfficerName,
                OfficerNIC = officers.OfficerNIC,
                OfficerPhoneNo = officers.OfficerPhoneNo
            };
            officer.OfficerPassword = _passwordHasher.HashPassword(officer, officers.OfficerPassword);
            _context.OfficerDetails.Add(officer);
            _context.SaveChanges();
            return "Officer added successfully.";
        }

        public string UpdateOfficer(OfficerUpdateDto officers)
        {
            var officer = _context.OfficerDetails.FirstOrDefault(o => o.OfficerID == officers.OfficerID);
            if (officer == null)
            {
                return "Officer not found.";
            }
            officer.OfficerName = officers.OfficerName;
            officer.OfficerNIC = officers.OfficerNIC;
            officer.OfficerPhoneNo = officers.OfficerPhoneNo;
            officer.OfficerPassword = _passwordHasher.HashPassword(officer, officers.OfficerPassword);
            _context.SaveChanges();
            return "Officer updated successfully.";
        }
    }
}
