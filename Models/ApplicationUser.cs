using Microsoft.AspNetCore.Identity;

namespace MedicalPark.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string Name { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
        public string Gender { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty;
    }
}
