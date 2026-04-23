
namespace practicaExamenViernes.Dtos
{
    public class CharlaDto
    {
        public string Titulo { get; set; }
        public string? Descripcion { get; set; }

        // Imagen como archivo real
        public IFormFile? Imagen { get; set; }

        public int? IdUsuario { get; set; }
    }
}