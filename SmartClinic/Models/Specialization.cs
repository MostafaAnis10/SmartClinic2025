using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.Models
{
    public class Specialization
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; } 

        [ValidateNever]
        public List<Doctor>? doctors { get; set; }
    }
}
