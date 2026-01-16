using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using clase10.Models;

namespace clase10.Controllers
{
    public class CursoController : Controller
    {
        private readonly testbdcontext _context;

        public CursoController(testbdcontext context)
        {
            _context = context;
        }

        // GET: Curso
        public async Task<IActionResult> Index()
        {
            // .Include carga los datos del Estudiante relacionado (Eager Loading)
            var cursos = _context.Cursos.Include(c => c.EstudianteModel);
            return View(await cursos.ToListAsync());
        }

        // GET: Curso/Create
        public IActionResult Create()
        {
            // Cargamos la lista de estudiantes para el Select de la vista
            ViewData["EstudianteModelId"] = new SelectList(_context.Estudiantes, "Id", "Nombre");
            return View();
        }

        // POST: Curso/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CursoModel curso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(curso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EstudianteModelId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", curso.EstudianteModelId);
            return View(curso);
        }
    }
}