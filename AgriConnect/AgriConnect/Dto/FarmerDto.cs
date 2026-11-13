using Microsoft.AspNetCore.Identity;

namespace AgriConnect.Dto
{
    public class FarmerDto
    {
        public int FarmerID { get; set; }
        public string? FarmerNIC { get; set; }
        public string? Farmername { get; set; }
        public string? FarmerPhoneNo { get; set; }
        public string? FarmerPassword { get; set; }
    }
}
