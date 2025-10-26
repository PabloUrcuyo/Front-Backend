
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend_dotnet.Data;
using backend_dotnet.Models;

namespace backend_dotnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudiantesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EstudiantesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEstudiantes()
        {
            var estudiantes = await _context.Estudiantes.Include(e => e.TipoSangre).ToListAsync();
            return Ok(estudiantes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEstudiante(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
            return Ok(estudiante);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEstudiante(int id, Estudiante estudiante)
        {
            var existing = await _context.Estudiantes.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Carne = estudiante.Carne;
            existing.Nombres = estudiante.Nombres;
            existing.Apellidos = estudiante.Apellidos;
            existing.Direccion = estudiante.Direccion;
            existing.Telefono = estudiante.Telefono;
            existing.CorreoElectronico = estudiante.CorreoElectronico;
            existing.IdTipoSangre = estudiante.IdTipoSangre;
            existing.FechaNacimiento = estudiante.FechaNacimiento;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstudiante(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null) return NotFound();

            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
