using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.Models
{
    public class Clinic
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [StringLength(15)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [ValidateNever]
        public List<Doctor>? doctors { get; set; }
    }
}
