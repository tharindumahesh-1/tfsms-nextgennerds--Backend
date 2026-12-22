using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class AppUser : IdentityUser
    {
        [PersonalData]
        [Column(TypeName = "nvarchar(100)")]
        public string lastName { get; set; } = null!;
        [PersonalData]
        [Column(TypeName = "nvarchar(100)")]
        public string firstName { get; set; } = null!;
        [PersonalData]
        [Column(TypeName = "nvarchar(12)")]
        public string MobileNo { get; set; } = null!;
        // CRITICAL: The custom 'Role' property MUST be removed.
        // Roles are managed by Identity's built-in mechanisms (UserManager, RoleManager).
        [PersonalData]
        [Column(TypeName = "nvarchar(12)")]
        public string Role { get; set; }
    }
}
