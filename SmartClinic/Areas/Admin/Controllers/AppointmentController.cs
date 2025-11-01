using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;
using SmartClinic.Repository.IRepository;
using SmartClinic.View_Models;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace SmartClinic.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AppointmentController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IClinicRepository _clinicRepository;
        private readonly IPatientRepository _patientRepository;

        public AppointmentController(IMapper mapper ,IAppointmentRepository appointmentRepository ,IDoctorRepository doctorRepository,IClinicRepository clinicRepository,IPatientRepository patientRepository)
        {
            this._mapper = mapper;
            this._appointmentRepository = appointmentRepository;
            this._doctorRepository = doctorRepository;
            this._clinicRepository = clinicRepository;
            this._patientRepository = patientRepository;
        }
        public IActionResult Index(string? search, int page = 1, int pageSize = 5)
        {
           
            var allAppoint = _appointmentRepository.Get(includes: [a => a.Doctor, a => a.Clinic, a => a.Patient]).ToList();
            if (!string.IsNullOrWhiteSpace(search))
            {
                allAppoint = allAppoint.Where(a=>a.Patient.FullName.Contains(search)).ToList();
            }

            #region Paggination
            var totalAppoint = allAppoint.Count();
            var totalPages = (int)Math.Ceiling((double)totalAppoint / pageSize);
            var appoint = allAppoint.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            #endregion
            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            //  تحويل البيانات إلى ViewModel
            var appointVMList = _mapper.Map<List<AppointmentVM>>(appoint);

            // إرجاع النتيجة للعرض
            return View(appointVMList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Doctors = _doctorRepository.Get();
            ViewBag.Clinics = _clinicRepository.Get();
            ViewBag.Patients = _patientRepository.Get();
            return View();
        }
        [HttpPost]
        public IActionResult Create(AppointmentVM appointmentVM)
        {
            if(ModelState.IsValid)
            {
                appointmentVM.Id = 0;

                var appoint = _mapper.Map<Appointment>(appointmentVM);

                // تأكد إنك ما بتنشئش Clinic جديدة بالغلط
                appoint.Doctor = null;
                appoint.Clinic = null;
                appoint.Patient = null;

                appoint.DoctorId = appointmentVM.DoctorId;
                appoint.ClinicId = appointmentVM.ClinicId;
                appoint.PatientId = appointmentVM.PatientId;

                _appointmentRepository.Create(appoint);
                _appointmentRepository.Commit();


                TempData["Success"] = "Appointment created successfully!";
                return RedirectToAction("Index");
            }
            ViewBag.Doctors = _doctorRepository.Get();
            ViewBag.Clinics = _clinicRepository.Get();
            ViewBag.Patients = _patientRepository.Get();
            return View(appointmentVM);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var appointById = _appointmentRepository.GetOne(a=>a.Id == id, includes:[a=>a.Doctor , a=>a.Clinic ,a=>a.Patient ]);

            if(appointById == null)
                return RedirectToAction("NotFoundPage", "Home");

            var appointVM = _mapper.Map<AppointmentVM>(appointById);
            ViewBag.Doctors = _doctorRepository.Get();
            ViewBag.Clinics = _clinicRepository.Get();
            ViewBag.Patients = _patientRepository.Get();

            return View(appointVM);
        }
        [HttpPost]
        public IActionResult Edit(int id , AppointmentVM appointmentVM)
        {
            if (ModelState.IsValid)
            {
                var appointById = _appointmentRepository.GetOne(a => a.Id == id, includes: [a => a.Doctor, a => a.Clinic, a => a.Patient]);
                if (appointById == null)
                {
                    return RedirectToAction("NotFoundPage", "Home");

                }

                _mapper.Map(appointmentVM, appointById);

                appointById.DoctorId = appointmentVM.DoctorId;
                appointById.ClinicId = appointmentVM.ClinicId;
                appointById.PatientId = appointmentVM.PatientId;

                appointById.Doctor = null;
                appointById.Clinic = null;
                appointById.Patient = null;

                _appointmentRepository.Edit(appointById);
                _appointmentRepository.Commit();
                
                return RedirectToAction(nameof(Index));

            }
            ViewBag.Doctors = _doctorRepository.Get();
            ViewBag.Clinics = _clinicRepository.Get();
            ViewBag.Patients = _patientRepository.Get();
            return View(appointmentVM);
        }

        public IActionResult Delete(int id)
        {
            var appointById = _appointmentRepository.GetOne(a => a.Id == id);
            if (appointById == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }

            _appointmentRepository.Delete(appointById);
            _appointmentRepository.Commit();
            TempData["SuccessMessage"] = "Clinic deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
