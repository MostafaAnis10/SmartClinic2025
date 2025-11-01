using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;
using SmartClinic.View_Models;

namespace SmartClinic.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class PatientController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IPatientRepository _patientRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public PatientController(IMapper mapper , IPatientRepository patientRepository ,IAppointmentRepository appointmentRepository)
        {
            this._mapper = mapper;
            this._patientRepository = patientRepository;
            this._appointmentRepository = appointmentRepository;
        }
        public IActionResult Index(string? search, int page = 1 , int pageSize = 5  )
        {
            var pationt = _patientRepository.Get().ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                pationt = pationt.Where(p=>p.FullName.Contains(search)).ToList();
            }

            var pointVM = _mapper.Map<List<PatienVM>>(pationt);
            //حساب عدد المواعيد لكل مريض
            foreach (var item in pointVM)
            {
                item.AppointmentsCount = _appointmentRepository.Get().Count(p => p.PatientId == item.Id);
            }
            var totalPage = pointVM.Count();
            var pages = (int)Math.Ceiling((double)totalPage / pageSize);
            var pageCurent = pointVM.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Search = search;
           ViewBag.CurrentPage = page;
            ViewBag.TotalPages = pages;
            return View(pageCurent);
        }

        [HttpGet]
        public IActionResult Create()
        {
            
            return View(new PatienVM());
        }
        [HttpPost]
        public IActionResult Create(PatienVM patienVM)
        {
            if (ModelState.IsValid)
            {
                var pationt = _mapper.Map<Patient>(patienVM);
                //var pationt = new Patient
                //{
                //    Id = patienVM.Id,
                //    PhoneNumber = patienVM.PhoneNumber,
                //    Address = patienVM.Address,
                //    Email = patienVM.Email,
                //    FullName = patienVM.FullName,
                //    DateOfBirth = patienVM.DateOfBirth,

                //};
                _patientRepository.Create(pationt);
                _patientRepository.Commit();
                TempData["Success"] = "Patient added successfully!";
                return RedirectToAction(nameof(Index));

            }
            return View(patienVM);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var pationtById = _patientRepository.GetOne(e=>e.Id == id);

            if (pationtById == null)
                return RedirectToAction("NotFoundPage", "Home");
            // نحول من Model إلى ViewModel
            var patientVM = _mapper.Map<PatienVM>(pationtById);
            return View(patientVM);
        }
        [HttpPost]
        public IActionResult Edit(PatienVM patienVM , int id)
        {
            if (ModelState.IsValid)
            {
                var pationtById = _patientRepository.GetOne(e => e.Id == id);

                _mapper.Map(patienVM , pationtById);
                _patientRepository.Edit(pationtById);
                _patientRepository.Commit();

                return RedirectToAction(nameof(Index));
            }

            return View(patienVM);
        }

        public IActionResult Delete(int id)
        {
            var pationtById = _patientRepository.GetOne(e => e.Id == id);

            if (pationtById == null)
                return RedirectToAction("NotFoundPage", "Home");

            _patientRepository.Delete(pationtById);
            _patientRepository.Commit();
            return RedirectToAction("Index");
        }
    }
}
