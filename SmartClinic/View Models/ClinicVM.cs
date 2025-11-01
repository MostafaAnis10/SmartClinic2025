using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SmartClinic.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.View_Models
{
    public class ClinicVM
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
        public List<Doctor>? ListDoctors { get; set; }
        public List<int>? SelectedDoctors { get; set; }

        [ValidateNever]
        public List<DoctorVM>? Doctors { get; set; }
    }
}
