using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using practicaExamenViernes.Dtos;
using practicaExamenViernes.Helpers;
using practicaExamenViernes.Models;
using practicaExamenViernes.Repositories;

namespace practicaExamenViernes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharlasController : ControllerBase
    {
        private readonly CharlasRepository repository;
        private readonly HelperConvertirFoto helperConvertirFoto;
        private readonly IWebHostEnvironment hostEnvironment;

        public CharlasController(
            CharlasRepository repository,
            HelperConvertirFoto helperConvertirFoto,
            IWebHostEnvironment hostEnvironment
        )
        {
            this.repository = repository;
            this.helperConvertirFoto = helperConvertirFoto;
            this.hostEnvironment = hostEnvironment;
        }

        [HttpGet]
        public async Task<ActionResult<List<Charla>>> GetCharlas()
        {
            var charlas = await repository.GetCharlasAsync();
            return Ok(charlas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Charla>> GetCharla(int id)
        {
            Charla? charla = await repository.GetCharlaByIdAsync(id);
            if (charla == null)
                return NotFound($"No se encontró la charla con id {id}.");
            return Ok(charla);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCharla([FromForm] CharlaDto charlaDto)
        {
            if (charlaDto == null)
                return BadRequest("La charla no puede ser nula.");

            string? imagenUrl = null;
            if (charlaDto.Imagen != null)
            {
                byte[] imagenBytes = await helperConvertirFoto.ConvertirFotoABytesAsync(
                    charlaDto.Imagen
                );
                imagenUrl = await helperConvertirFoto.GuardarFotoAsync(
                    imagenBytes,
                    charlaDto.Imagen.FileName,
                    "Images"
                );
            }

            Charla charla = new Charla
            {
                Titulo = charlaDto.Titulo,
                Descripcion = charlaDto.Descripcion,
                Fecha = DateTime.Now,
                ImagenUrl = imagenUrl,
                IdUsuario = charlaDto.IdUsuario,
            };

            await repository.CreateCharlaAsync(
                charla.Titulo,
                charla.Descripcion,
                charla.Fecha,
                charla.ImagenUrl,
                charla.IdUsuario
            );
            return Ok(charla);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCharla(int id, [FromForm] CharlaDto charlaDto)
        {
            if (charlaDto == null)
                return BadRequest("La charla no puede ser nula.");

            // Recuperamos la charla existente para mantener la imagen si no se envía una nueva
            Charla? existente = await repository.GetCharlaByIdAsync(id);
            if (existente == null)
                return NotFound($"No se encontró la charla con id {id}.");

            string? imagenUrl = existente.ImagenUrl;
            if (charlaDto.Imagen != null)
            {
                byte[] imagenBytes = await helperConvertirFoto.ConvertirFotoABytesAsync(
                    charlaDto.Imagen
                );
                imagenUrl = await helperConvertirFoto.GuardarFotoAsync(
                    imagenBytes,
                    charlaDto.Imagen.FileName,
                    "Images"
                );
            }

            bool actualizado = await repository.UpdateCharlaAsync(
                id,
                charlaDto.Titulo,
                charlaDto.Descripcion,
                imagenUrl,
                charlaDto.IdUsuario
            );
            if (!actualizado)
                return NotFound($"No se encontró la charla con id {id}.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCharla(int id)
        {
            bool eliminado = await repository.DeleteCharlaAsync(id);
            if (!eliminado)
                return NotFound($"No se encontró la charla con id {id}.");
            return NoContent();
        }

        //Controler para ver imagenes
        [HttpGet("{carpeta}/{nombreArchivo}")]
        // Aquí puedes poner [Authorize] si usas JWT, o cualquier lógica de acceso
        public IActionResult GetImagen(string carpeta, string nombreArchivo)
        {
            // Evita path traversal
            if (nombreArchivo.Contains("..") || carpeta.Contains(".."))
                return BadRequest();

            string path = Path.Combine(hostEnvironment.ContentRootPath, "Images", nombreArchivo);

            if (!System.IO.File.Exists(path))
                return NotFound();

            // Puedes añadir aquí lógica de autorización:
            // if (!UsuarioTieneAcceso()) return Forbid();

            var stream = System.IO.File.OpenRead(path);
            return File(stream, "image/webp");
        }
    }
}
