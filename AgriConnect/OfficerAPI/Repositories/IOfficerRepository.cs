using AgriConnect.Data.Models;
using AgriConnect.Dto;

namespace AgriConnect.Repositories
{
    public interface IOfficerRepository
    {
        List<Officer> GetOfficerDetails();
        string AddOfficer(OfficerDto officers);
        string UpdateOfficer(OfficerUpdateDto officers);
    }
}
