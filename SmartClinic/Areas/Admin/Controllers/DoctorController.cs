using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;
using SmartClinic.Repository.IRepository;
using SmartClinic.View_Models;
using System.Linq.Expressions;
using System.Numerics;

namespace SmartClinic.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class DoctorController : Controller
    {
        //ApplicationDbContext dbContext = new ApplicationDbContext();
        //ApplicationDbContext dbContext = new ApplicationDbContext();
        //private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IDoctorRepository _doctorRepository;
        private readonly ISpecializationRepository _specializationRepository;

        public DoctorController(IMapper mapper , IDoctorRepository doctorRepository ,ISpecializationRepository specializationRepository )
        {
            this._mapper = mapper;
            this._doctorRepository = doctorRepository;
            this._specializationRepository = specializationRepository;
            //this._dbContext = dbContext;
        }
        public IActionResult Index(string? search, int page = 1, int pageSize = 5)
        {
            // نجيب كل الدكاترة مع التخصص
            //var query = _doctorRepository.Get(
            //    includes: new Expression<Func<Doctor, object>>[] { d => d.specialization }
            //).AsQueryable();
            var query = _doctorRepository.Get(includes: [d => d.specialization]).AsQueryable();

            //  لو في بحث، نفلتر النتائج
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d => d.FullName.Contains(search));
            }

            // نحول للعرض (DoctorVM)
            var doctors = query
                .Select(d => new DoctorVM
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Email = d.Email,
                    PhoneNumber = d.PhoneNumber,
                    ImgPath = d.Img,
                    SpecializationName = d.specialization!.Name ?? "No specialization"
                })
                .ToList();

            // نجهز الترقيم
            var totalDoctors = doctors.Count();
            var totalPages = (int)Math.Ceiling((double)totalDoctors / pageSize);
            var paginatedDoctors = doctors.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // نرسل القيم للـ View
            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(paginatedDoctors);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new DoctorVM
            {
                specializationsList = _specializationRepository.Get().ToList(),
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Create(DoctorVM doctorVM ) 
        {
            if(ModelState.IsValid)
            {
                string? fileName = null;
                if (doctorVM.ImageFile != null && doctorVM.ImageFile.Length > 0)
                {
                    // مسار مجلد الصور داخل wwwroot
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "doctors");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    // توليد اسم فريد للصورة
                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(doctorVM.ImageFile.FileName);
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        doctorVM.ImageFile.CopyTo(stream);
                    }
                }

                var doctor = new Doctor
                {
                    FullName = doctorVM.FullName,
                    Email = doctorVM.Email,
                    PhoneNumber = doctorVM.PhoneNumber,
                    Img = fileName, // حفظ اسم الصورة
                    SpecializationId = doctorVM.SpecializationId // ✅ أهم نقطة
                };
                _doctorRepository.Create(doctor);
                _doctorRepository.Commit();
                TempData["SuccessMessage"] = "Doctor added successfully ✅";
                return RedirectToAction("Index");
            }
            doctorVM.specializationsList = _specializationRepository.Get().ToList();
            
            return View(doctorVM);
        }

        [HttpGet]
        public IActionResult Edit(int id )
        {
            var doctor = _doctorRepository.GetOne(e=>e.Id == id);
            if (doctor == null)
            {
                return RedirectToAction("NotFoundPage","Home");
            }

            var doctorVM = new DoctorVM
            {

                Id = doctor.Id,
                FullName = doctor.FullName,
                Email = doctor.Email,
                PhoneNumber = doctor.PhoneNumber,
                ImgPath = doctor.Img,
                SpecializationId = doctor.SpecializationId,
                specializationsList = _specializationRepository.Get().ToList()

            };
            
            return View(doctorVM);
        }
        [HttpPost]
        public IActionResult Edit(int id , DoctorVM doctorVM)
        {
            if (ModelState.IsValid)
            {
            var doctor = _doctorRepository.GetOne(e => e.Id == id);
                string? fileName = doctor.Img; // الصورة القديمة
                if (doctorVM.ImageFile != null && doctorVM.ImageFile.Length > 0)
                {
                    // مسار مجلد الصور داخل wwwroot
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "doctors");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    // حذف الصورة القديمة (اختياري)
                    if (!string.IsNullOrEmpty(doctor.Img))
                    {
                        string oldPath = Path.Combine(uploadFolder, doctor.Img);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                    // توليد اسم فريد للصورة
                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(doctorVM.ImageFile.FileName);
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        doctorVM.ImageFile.CopyTo(stream);
                    }
                }

                // تحديث البيانات
                doctor.FullName = doctorVM.FullName;
                doctor.Email = doctorVM.Email;
                doctor.PhoneNumber = doctorVM.PhoneNumber;
                doctor.SpecializationId = doctorVM.SpecializationId;
                doctor.Img = fileName;

                _doctorRepository.Commit();

                return RedirectToAction("Index");

            }
            doctorVM.specializationsList = _specializationRepository.Get().ToList();
            return View(doctorVM);
        }

       
        public IActionResult Details(int id)
        {
            //var doctor = _dbContext.doctors.Include(e=>e.specialization).FirstOrDefault(e=>e.Id == id);
            var doctor = _doctorRepository.GetOne(
                e => e.Id == id,
                includes:  [ d => d.specialization ]  );

            if (doctor == null)
                return RedirectToAction("NotFoundPage", "Home");

            var doctorVM = new DoctorVM
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Email = doctor.Email,
                PhoneNumber = doctor.PhoneNumber,
                ImgPath = doctor.Img,
                SpecializationName = doctor.specialization!.Name


            };
            return View(doctorVM);
        }

        public IActionResult Delete(int id)
        {
            var doctor = _doctorRepository.GetOne(e => e.Id == id);
            if (doctor != null)
            {
                // مسار مجلد الصور داخل wwwroot
                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "doctors");

                // حذف الصورة القديمة إن وجدت
                if (!string.IsNullOrEmpty(doctor.Img))
                {
                    string imagePath = Path.Combine(uploadFolder, doctor.Img);
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }

                // حذف الدكتور من قاعدة البيانات
               _doctorRepository.Delete(doctor);
                _doctorRepository.Commit();
            }
            
            return RedirectToAction("Index");
        }

     
    }
}
