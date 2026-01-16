using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clase10.Models;

namespace clase10.Controllers
{
    public class EstudianteController : Controller
    {
        private readonly testbdcontext _context;

        public EstudianteController(testbdcontext context)
        {
            _context = context;
        }

        // GET: Estudiante
        public async Task<IActionResult> Index()
        {
            // Obtiene la lista desde MySQL (MAMP)
            return View(await _context.Estudiantes.ToListAsync());
        }

        // GET: Estudiante/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estudiante/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstudianteModel estudiante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(estudiante);
        }
    }
}