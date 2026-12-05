using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace OfficerAPI.Repositories.Interface
{
    public interface IOfficerRepository
    {
        Officer? GetOfficerDetails(string officerNic, string plainPassword);
        string AddOfficer(OfficerDto officers);
        string UpdateOfficer(OfficerUpdateDto officers);
    }
}
