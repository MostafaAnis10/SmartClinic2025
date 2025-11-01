using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repository.IRepository;
using SmartClinic.View_Models;
using System.Drawing.Printing;
using System.Linq.Expressions;

namespace SmartClinic.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class ClinicController : Controller
    {
        
        private readonly IMapper _mapper;
        private readonly IClinicRepository _clinicRepository;
        private readonly IDoctorRepository _doctorRepository;

        public ClinicController(IMapper mapper,IClinicRepository clinicRepository , IDoctorRepository doctorRepository)
        {
            
            this._mapper = mapper;
            this._clinicRepository = clinicRepository;
            this._doctorRepository = doctorRepository;
        }
        public IActionResult Index(string? search, int page = 1 , int pageSize = 5)
        {
            //var clinc = _clinicRepository.Get(includes:new Expression<Func<Clinic, object>>[]{ c=>c.doctors}).ToList();
            var clinc = _clinicRepository.Get(includes:[c => c.doctors ]).ToList();
            //var clinc = _dbContext.clinics.Include(c => c.doctors).ToList();
            if (!string.IsNullOrWhiteSpace(search))
            {
                clinc = clinc.Where(c => c.Name.Contains(search)|| c.doctors.Any(d=>d.FullName.Contains(search))).ToList();
            }
            var totalClinic = clinc.Count();
            var totalPages = (int)Math.Ceiling((double)totalClinic / pageSize);
            var clin = clinc.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            return View(clin);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new ClinicVM
            {
                ListDoctors = _doctorRepository.Get().ToList(),
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ClinicVM clinicVM)
        {
           if (ModelState.IsValid)
            {

                var clincs = _mapper.Map<Clinic>(clinicVM) ;
                _clinicRepository.Create(clincs);
                _clinicRepository.Commit();

                if (clinicVM.SelectedDoctors != null && clinicVM.SelectedDoctors.Any())
                {
                    var selectedDocs = _doctorRepository.Get()
                        .Where(d => clinicVM.SelectedDoctors.Contains(d.Id))
                        .ToList();

                    foreach (var doc in selectedDocs)
                    {
                        doc.ClinicId = clincs.Id;
                    }

                    _doctorRepository.Commit();
                }
                return RedirectToAction(nameof(Index));
            }

            clinicVM.ListDoctors = _doctorRepository.Get().ToList();
            return View(clinicVM);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // نجيب العيادة ومعاها الأطباء المرتبطين بيها
            var clinicById = _clinicRepository.GetOne(c => c.Id == id, includes: [ c => c.doctors ]);
            //var clinicById = _clinicRepository.GetOne(c => c.Id == id);
            if(clinicById == null)
            {
                return RedirectToAction("NotFoundPage", "Home");

            }
            // نحول العيادة إلى ViewModel عشان نعرض بياناتها في الفورم
            var clincs = _mapper.Map<ClinicVM>(clinicById);
            clincs.ListDoctors = _doctorRepository.Get().ToList();
            clincs.SelectedDoctors = clinicById.doctors.Select(d => d.Id).ToList();
            //clinicVM.ListDoctors = _clinicRepository.Get(includes: new Expression<Func<Clinic, object>>[] { c => c.doctors }).ToList();
            return View(clincs);

        }
        [HttpPost]
        public IActionResult Edit(ClinicVM clinicVM , int id)
        {
            if (ModelState.IsValid)
            {
                var clinicById = _clinicRepository.GetOne(c => c.Id == id, includes: new Expression<Func<Clinic, object>>[] { c => c.doctors });
                if (clinicById == null)
                {
                    return RedirectToAction("NotFoundPage", "Home");
                }

                // تحديث الأطباء المرتبطين
              _mapper.Map(clinicVM , clinicById);
                _clinicRepository.Edit(clinicById);
                _clinicRepository.Commit();

                var currentDoctors = _doctorRepository.Get().Where(d => d.ClinicId == clinicById.Id).ToList();

                //  نفصلهم مؤقتاً
                foreach (var doc in currentDoctors)
                {
                    doc.ClinicId = null;
                }

                // نربط الأطباء المختارين حالياً بالعيادة
                if (clinicVM.SelectedDoctors != null)
                {
                    var selectedDoctors = _doctorRepository.Get()
                        .Where(d => clinicVM.SelectedDoctors.Contains(d.Id))
                        .ToList();

                    foreach (var doc in selectedDoctors)
                    {
                        doc.ClinicId = clinicById.Id;
                    }
                }

                _doctorRepository.Commit();
                return RedirectToAction(nameof(Index));
            }
            clinicVM.ListDoctors =_doctorRepository.Get().ToList();
            return View(clinicVM);
        }

        public IActionResult Details(int id)
        {
            var clinicById = _clinicRepository.GetOne(c => c.Id == id, includes: new Expression<Func<Clinic, object>>[] { c => c.doctors });
            if (clinicById == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            var clinicVM = _mapper.Map<ClinicVM>(clinicById);
            clinicVM.ListDoctors = clinicById.doctors.ToList();

            return View(clinicVM);
        }

        public IActionResult Delete(int id)
        {
            var clinic = _clinicRepository.GetOne(c => c.Id == id);

            if(clinic == null)
                return RedirectToAction("NotFoundPage", "Home");

            _clinicRepository.Delete(clinic);
            _clinicRepository.Commit();
            return RedirectToAction(nameof(Index));
        }

    }
}
