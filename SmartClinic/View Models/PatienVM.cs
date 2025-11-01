using System.ComponentModel.DataAnnotations;

namespace SmartClinic.View_Models
{
    public class PatienVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter patient's full name")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter phone number")]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(250)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        // Optional: عدد المواعيد لو حابب تعرضه في الجدول
        [Display(Name = "Appointments Count")]
        public int? AppointmentsCount { get; set; }
    }
}
