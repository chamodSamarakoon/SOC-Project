using AgriConnect.Data.Models;
using AgriConnect.Data;
using AgriConnect.Dto;
using Microsoft.AspNetCore.Identity;
using OfficerAPI.Repositories.Interface;

namespace OfficerAPI.Repositories.Services
{
    public class VerificationRepository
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
            bool verificationExists = _context.VerificationDetails.Any(v => v.VerificationID == verification.VerificationID);
            if (verificationExists)
            {
                return "VerificationID already exists.";
            }
            var newVerification = new Verification
            {
                VerificationID = verification.VerificationID,
                VerificationType = verification.VerificationType,
                VerificationTypeId = verification.VerificationTypeId,
                ReviewedDateTime = verification.ReviewedDateTime,
                Status = verification.Status,
                Recommendation = verification.Recommendation
            };
            _context.VerificationDetails.Add(newVerification);
            _context.SaveChanges();
            return "Verification added successfully.";
        }

    }
}
