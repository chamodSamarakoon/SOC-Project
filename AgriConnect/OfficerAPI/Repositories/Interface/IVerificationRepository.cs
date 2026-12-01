using AgriConnect.Data.Models;
using OfficerAPI.Dto;

namespace OfficerAPI.Repositories.Interface
{
    public interface IVerificationRepository
    {
        List<Verification> GetVerificationDetails();
        string AddVerification(VerificationDto verification);
    }
}
