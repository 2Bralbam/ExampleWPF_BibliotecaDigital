using ExampleWPF.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExampleWPF.Repositories
{
    public class LibrosRepository
    {
        private readonly BibliotecadigitalContext _context;
        public LibrosRepository(BibliotecadigitalContext ctx)
        {
            _context = ctx;
        }

        public async Task<List<Libro>> GetAllLibros()
        {
            return await _context.Libro.Include(x => x.IdAutorNavigation).ToListAsync();
        }
    }
}
