using AgriConnect.Data.Models;
using AgriConnect.Data;
using OfficerAPI.Dto;
using Microsoft.AspNetCore.Identity;
using OfficerAPI.Repositories.Interface;

namespace OfficerAPI.Repositories.Services
{
    public class VerificationRepository : IVerificationRepository
    {
        private readonly AgriConnectDBContext _context;
        public VerificationRepository(AgriConnectDBContext context)
        {
            _context = context;
        }
        public List<Verification> GetVerificationDetails()
        {
            return _context.VerificationDetails.ToList();
        }
        public string AddVerification(VerificationDto verification)
        {
            var newVerification = new Verification
            {
                VerificationType = verification.VerificationType,
                VerificationTypeId = verification.VerificationTypeId,
                Status = verification.Status,
            };
            _context.VerificationDetails.Add(newVerification);
            _context.SaveChanges();
            return "Verification added successfully.";
        }
    }

}