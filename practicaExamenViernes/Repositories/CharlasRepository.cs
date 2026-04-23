using Microsoft.EntityFrameworkCore;
using practicaExamenViernes.Data;
using practicaExamenViernes.Models;

namespace practicaExamenViernes.Repositories
{
    public class CharlasRepository
    {
        private CharlasContext _context;

        public CharlasRepository(CharlasContext context)
        {
            _context = context;
        }

        public async Task<List<Charla>> GetCharlasAsync()
        {
            return await this._context.Charlas.ToListAsync();
        }

        public async Task<Charla?> GetCharlaByIdAsync(int id)
        {
            return await this._context.Charlas.FindAsync(id);
        }

        public async Task CreateCharlaAsync(string titulo, string? descripcion, DateTime fecha, string? imagenUrl, int? idUsuario)
        {
            Charla charla = new Charla
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Fecha = fecha,
                ImagenUrl = imagenUrl,
                IdUsuario = idUsuario
            };
            this._context.Charlas.Add(charla);
            await this._context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCharlaAsync(int id, string titulo, string? descripcion, string? imagenUrl, int? idUsuario)
        {
            Charla? charla = await this._context.Charlas.FindAsync(id);
            if (charla == null) return false;

            charla.Titulo = titulo;
            charla.Descripcion = descripcion;
            charla.ImagenUrl = imagenUrl;
            charla.IdUsuario = idUsuario;

            await this._context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCharlaAsync(int id)
        {
            Charla? charla = await this._context.Charlas.FindAsync(id);
            if (charla == null) return false;

            this._context.Charlas.Remove(charla);
            await this._context.SaveChangesAsync();
            return true;
        }
    }
}