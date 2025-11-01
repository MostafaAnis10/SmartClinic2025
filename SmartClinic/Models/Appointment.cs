using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        [StringLength(200)]
        public string? Notes { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime AppointDate { get; set; }

        [Required, DataType(DataType.Time)]
        public DateTime AppointTime { get; set; }

        public Status status { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [ForeignKey(nameof(DoctorId))]
        [ValidateNever]
        public Doctor? Doctor { get; set; }
        [Required]
        public int ClinicId { get; set; }

        [ForeignKey(nameof(ClinicId))]
        [ValidateNever]
        public Clinic? Clinic { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey(nameof(PatientId))]
        [ValidateNever]
        public Patient? Patient { get; set; }
    }

   public enum Status 
    {
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2
    }

}
