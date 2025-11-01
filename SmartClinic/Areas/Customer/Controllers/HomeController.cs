using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;
using SmartClinic.Repository.IRepository;
using SmartClinic.View_Models;

namespace SmartClinic.Area.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        ApplicationDbContext dbContext = new ApplicationDbContext();
        private readonly ILogger<HomeController> _logger;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IClinicRepository _clinicRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly ISpecializationRepository _specializationRepository;

        public HomeController(ILogger<HomeController> logger,IMapper mapper , IAppointmentRepository appointmentRepository,IClinicRepository clinicRepository ,IDoctorRepository doctorRepository ,IPatientRepository patientRepository,ISpecializationRepository specializationRepository )
        {
            _logger = logger;
            this._mapper = mapper;
            this._appointmentRepository = appointmentRepository;
            this._clinicRepository = clinicRepository;
            this._doctorRepository = doctorRepository;
            this._patientRepository = patientRepository;
            this._specializationRepository = specializationRepository;
        }

        public IActionResult Index()
        {
            return View();
        }
       
        [HttpGet]
        [Authorize]
        public IActionResult CreateAppointment()
        {
            ViewBag.Doctors = _doctorRepository.Get();
            ViewBag.Clinics = _clinicRepository.Get();

            var stats = new AppointmentVM
            {
                DoctorsCount = _doctorRepository.Get().Count(),
                ClinicsCount = _clinicRepository.Get().Count(),
                PatientsCount = _patientRepository.Get().Count(),
                AppointmentsCount = _appointmentRepository.Get().Count()
            };
            return View(stats);
        }

        [HttpPost]
        
        public IActionResult CreateAppointment(AppointmentVM appointmentVM)
        {
            if (ModelState.IsValid)
            {
                
                var patient = new Patient
                {
                    FullName = appointmentVM.PatientName,
                    Email = appointmentVM.Email,
                    PhoneNumber = appointmentVM.PhoneNumber,
                    Address = appointmentVM.Address,
                    DateOfBirth = appointmentVM.DateOfBirth
                };
                _patientRepository.Create(patient);
                _patientRepository.Commit();
                var appoint = _mapper.Map<Appointment>(appointmentVM);
                appoint.Id = 0;
                // تأكد إنك ما بتنشئش Clinic جديدة بالغلط
                appoint.Doctor = null;
                appoint.Clinic = null;
                appoint.Patient = null;

                appoint.DoctorId = appointmentVM.DoctorId;
                appoint.ClinicId = appointmentVM.ClinicId;
                appoint.PatientId = patient.Id;

                _appointmentRepository.Create(appoint);
                _appointmentRepository.Commit();

                TempData["Success"] = "تم تسجيل الحجز بنجاح 🎉";
                return RedirectToAction(nameof(CreateAppointment));

            }
            ViewBag.Doctors = _doctorRepository.Get();
            ViewBag.Clinics = _clinicRepository.Get();
          
            return View(appointmentVM);
        }

        public IActionResult Doctors()
        {
            var doctors = _doctorRepository.Get(includes: [d => d.specialization]).ToList();
            return View(doctors);
        }

        public IActionResult Departments()
        {
            var dep = _specializationRepository.Get().ToList();
            return View(dep);
        }

        public IActionResult Clinic()
        {
            var clinic = _clinicRepository.Get(includes: [d=>d.doctors ,c=>c.doctors]).ToList();
            var clinicVMList = _mapper.Map<List<ClinicVM>>(clinic);
            

            return View(clinicVMList);
        }

        public IActionResult AccessDenied()
        {
            return View(); // هيروح للـ AccessDenied.cshtml
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
