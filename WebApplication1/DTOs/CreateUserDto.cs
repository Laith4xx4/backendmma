using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class CreateUserDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        // الدور الفني (اختياري)
        public int? TechnicianRoleId { get; set; }

        // دور ASP.NET Identity (Admin, Technician, Customer...)
        public string? RoleName { get; set; }
    }
}
