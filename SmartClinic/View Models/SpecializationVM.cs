using SmartClinic.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.View_Models
{
    public class SpecializationVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Specialization name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters.")]
        public string? Description { get; set; }

        // قائمة IDs للدكاترة المختارين
        public List<int>? SelectedDoctorIds { get; set; }
        // Optional: display doctors related to this specialization
        public List<Doctor>? ListDoctorNames { get; set; }
    }
}
