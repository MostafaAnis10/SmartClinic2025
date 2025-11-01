using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;
using SmartClinic.Repository.IRepository;
using SmartClinic.View_Models;
using System.Linq.Expressions;

namespace SmartClinic.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class SpecializationController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ISpecializationRepository _specializationRepository;
        private readonly IDoctorRepository _doctorRepository;

        public SpecializationController(IMapper mapper ,ISpecializationRepository specializationRepository ,IDoctorRepository doctorRepository)
        {
            this._mapper = mapper;
            this._specializationRepository = specializationRepository;
            this._doctorRepository = doctorRepository;
        }
        public IActionResult Index(string? search,int page = 1 , int sizePage =5)
        {
            //old
            //var specilize = _specializationRepository.Get(includes: new Expression<Func<Specialization, object>>[] { s => s.doctors }).ToList();
            var specilize = _specializationRepository.Get(includes: [e => e.doctors]).ToList();

            //Search

            if (!string.IsNullOrWhiteSpace(search))
            {
                specilize = specilize
                    .Where(a => a.Name != null && a.Name.Contains(search))
                    .ToList();
            }


            //Pagination
            var allPage = specilize.Count();
            var totalPage = (int)Math.Ceiling((double)allPage / sizePage);
            var curentPages = specilize.Skip((page-1)*sizePage).Take(sizePage).ToList();

            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPage;

            var speclizationVM = _mapper.Map<List<SpecializationVM>>(curentPages);

            foreach (var vm in speclizationVM)
            {
                var entity = curentPages.FirstOrDefault(s => s.Id == vm.Id);
                if (entity != null && entity.doctors != null)
                {
                    vm.ListDoctorNames = entity.doctors.ToList();
                }
            }

            return View(speclizationVM);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new SpecializationVM
            {
                ListDoctorNames = _doctorRepository.Get().ToList(),
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Create(SpecializationVM specializationVM)
        {
            if (ModelState.IsValid)
            {
                // إنشاء التخصص
                var specialization = _mapper.Map<Specialization>(specializationVM);
                _specializationRepository.Create(specialization);
                _specializationRepository.Commit();

                //  ربط الدكاترة المختارين بالتخصص الجديد
                if (specializationVM.SelectedDoctorIds != null)
                {
                    foreach (var doctorId in specializationVM.SelectedDoctorIds)
                    {
                        var doctor = _doctorRepository.GetOne(d => d.Id == doctorId);
                        if (doctor != null)
                        {
                            doctor.SpecializationId = specialization.Id;
                            _doctorRepository.Edit(doctor);
                        }
                    }
                    _doctorRepository.Commit();
                }
                return RedirectToAction("Index");
            }

    
            specializationVM.ListDoctorNames = _doctorRepository.Get().ToList();
            return View(specializationVM);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var specializ = _specializationRepository.GetOne(s => s.Id == id);

            if (specializ == null)
                return RedirectToAction("NotFoundPage", "Home");

            var specializationVM = _mapper.Map<SpecializationVM>(specializ);

            var allDoc = _doctorRepository.Get().ToList();
            specializationVM.ListDoctorNames = allDoc;

            // تحديد الدكاترة المختارين
            if (specializ.doctors != null)
            {
                specializationVM.SelectedDoctorIds = specializ.doctors.Select(d => d.Id).ToList();
            }

            return View(specializationVM);
        }
        [HttpPost]
        public IActionResult Edit(SpecializationVM specializationVM , int id)
        {
            if (ModelState.IsValid)
            {
                var specializ = _specializationRepository.GetOne(s=>s.Id == id);

                if (specializ == null)
                    return RedirectToAction("NotFoundPage", "Home");

                _mapper.Map(specializationVM,specializ);
                _specializationRepository.Edit(specializ);
                // إزالة جميع الدكاترة المرتبطين سابقًا
                if (specializ.doctors != null)
                {
                    foreach (var doc in specializ.doctors)
                    {
                        doc.SpecializationId = null;
                        _doctorRepository.Edit(doc);
                    }
                }

                //  ربط الدكاترة المختارين بالتخصص الجديد
                if (specializationVM.SelectedDoctorIds != null)
                {
                    foreach (var doctorId in specializationVM.SelectedDoctorIds)
                    {
                        var doctor = _doctorRepository.GetOne(d => d.Id == doctorId);
                        if (doctor != null)
                        {
                            doctor.SpecializationId = specializ.Id;
                            _doctorRepository.Edit(doctor);
                        }
                    }
                }

                _specializationRepository.Commit();
                    _doctorRepository.Commit();
                return RedirectToAction(nameof(Index));
            }
            specializationVM.ListDoctorNames = _doctorRepository.Get().ToList();
            return View(specializationVM);
        }

        public IActionResult Delete(int id)
        {
            var specialization = _specializationRepository.GetOne(s => s.Id == id, includes: [s => s.doctors]);

            if (specialization == null)
            {
                TempData["Error"] = "لم يتم العثور على هذا التخصص.";
                return RedirectToAction("Index");
            }

            // فصل الدكاترة المرتبطين بالتخصص قبل الحذف
            if (specialization.doctors != null && specialization.doctors.Any())
            {
                foreach (var doctor in specialization.doctors)
                {
                    doctor.SpecializationId = null;
                    _doctorRepository.Edit(doctor);
                }
                _doctorRepository.Commit();
            }

            // حذف التخصص
            _specializationRepository.Delete(specialization);
            _specializationRepository.Commit();

            TempData["Error"] = $"تم حذف التخصص ({specialization.Name}) بنجاح.";
            return RedirectToAction("Index");
        }
    }
}
