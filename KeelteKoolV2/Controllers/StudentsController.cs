using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Students;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KeelteKoolV2.Controllers
{
    public class StudentsController : Controller
    {
        private readonly KeelteKoolV2Context _context;
        private readonly IStudentsServices _studentsServices;

        public StudentsController(KeelteKoolV2Context context, IStudentsServices studentsServices)
        {
            _context = context;
            _studentsServices = studentsServices;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .OrderBy(x => x.LastName)
                .Take(20)
                .Select(x => new StudentViewModel
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    CreatedAt = x.CreatedAt,
                    ModifiedAt = x.ModifiedAt
                })
                .ToListAsync();

            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCreateUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _studentsServices.Create(new StudentDTO
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserID = model.UserID
            });

            if (result == null)
            {
                ModelState.AddModelError(string.Empty, "Student could not be created.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _studentsServices.DetailAsync(id.Value);
            if (student == null)
            {
                return NotFound();
            }

            return View(new StudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                CreatedAt = student.CreatedAt,
                ModifiedAt = student.ModifiedAt
            });
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _studentsServices.DetailAsync(id.Value);
            if (student == null)
            {
                return NotFound();
            }

            return View(new StudentCreateUpdateViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                UserID = student.UserID,
                CreatedAt = student.CreatedAt,
                ModifiedAt = student.ModifiedAt
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Guid id, StudentCreateUpdateViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _studentsServices.Update(new StudentDTO
            {
                Id = id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserID = model.UserID
            });

            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _studentsServices.DetailAsync(id.Value);
            if (student == null)
            {
                return NotFound();
            }

            return View(new StudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                CreatedAt = student.CreatedAt,
                ModifiedAt = student.ModifiedAt
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var result = await _studentsServices.Delete(id);
            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
