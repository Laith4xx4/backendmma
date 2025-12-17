using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class UserDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }


        public string? RoleName { get; set; }

        // لا حاجة لـ RoleId أو IdentityRole هنا عند التحديث
    }
}
