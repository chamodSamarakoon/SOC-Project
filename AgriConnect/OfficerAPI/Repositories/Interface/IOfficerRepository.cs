using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace OfficerAPI.Repositories.Interface
{
    public interface IOfficerRepository
    {
        List<Officer> GetOfficerDetails();
        string AddOfficer(OfficerDto officers);
        string UpdateOfficer(OfficerUpdateDto officers);
    }
}
