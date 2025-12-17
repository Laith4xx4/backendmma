using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class UpdateUserDto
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

        // الدور الفني (اختياري)
        public int? TechnicianRoleId { get; set; }

        // دور ASP.NET Identity (Admin, Technician, Customer...)
        public string? RoleName { get; set; }
    }
}
