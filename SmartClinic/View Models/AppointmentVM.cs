using System.ComponentModel.DataAnnotations;

namespace SmartClinic.View_Models
{
    public class AppointmentVM
    {
        public int Id { get; set; }

        [Display(Name = "Appointment Date")]
        [Required(ErrorMessage = "Please select appointment date")]
        [DataType(DataType.Date)]
        public DateTime AppointDate { get; set; }

        [Display(Name = "Appointment Time")]
        [Required(ErrorMessage = "Please select appointment time")]
        [DataType(DataType.Time)]
        public DateTime AppointTime { get; set; }

        [StringLength(200)]
        public string? Notes { get; set; }

        [Display(Name = "Status")]
        public int Status { get; set; }

        // Doctor
        [Required(ErrorMessage = "Please select doctor")]
        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }

        // Clinic
        [Required(ErrorMessage = "Please select clinic")]
        [Display(Name = "Clinic")]
        public int ClinicId { get; set; }
        public string? ClinicName { get; set; }

        // Patient info
        [Required(ErrorMessage = "Please select patient")][Display(Name = "Patient")]
        public int PatientId { get; set; }
        [Required(ErrorMessage = "Please enter full name")]
        [Display(Name = "Full Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter phone number")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        // Stats
        public int DoctorsCount { get; set; }
        public int ClinicsCount { get; set; }
        public int PatientsCount { get; set; }
        public int AppointmentsCount { get; set; }
    }
}
