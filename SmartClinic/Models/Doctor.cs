using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        [MinLength(3)]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [RegularExpression("^.*\\.(png|jpg)$")]
        public string? Img { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        
        public int? SpecializationId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(SpecializationId))]
        public Specialization? specialization { get; set; }

        // 👇 العلاقة مع Clinic
        public int? ClinicId { get; set; }

        [ValidateNever]
        [ForeignKey(nameof(ClinicId))]
        public Clinic? Clinic { get; set; }
    }
}
