using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SmartClinic.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.View_Models
{
    public class DoctorVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الطبيب مطلوب")]
        [MinLength(3, ErrorMessage = "الاسم لازم يكون على الأقل 3 حروف")]
        [MaxLength(100, ErrorMessage = "الاسم لا يمكن أن يزيد عن 100 حرف")]
        public string FullName { get; set; } = string.Empty;

        // لرفع صورة جديدة من المستخدم
        public IFormFile? ImageFile { get; set; }

        // لعرض الصورة القديمة وقت التعديل
        public string? ImgPath { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [StringLength(15, ErrorMessage = "رقم الهاتف لا يمكن أن يزيد عن 15 رقم")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب اختيار التخصص")]
        public int? SpecializationId { get; set; }

        // لعرض اسم التخصص في الجدول أو التفاصيل
        public string? SpecializationName { get; set; }
        [ValidateNever]
        public List<Specialization> specializationsList { get; set; }
    }
}
