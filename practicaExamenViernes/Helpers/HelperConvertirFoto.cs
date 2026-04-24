using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace practicaExamenViernes.Helpers
{
    public class HelperConvertirFoto
    {
        private IWebHostEnvironment hostEnvironment;

        public HelperConvertirFoto(IWebHostEnvironment hostEnvironment)
        {
            this.hostEnvironment = hostEnvironment;
        }

        public async Task<byte[]> ConvertirFotoABytesAsync(IFormFile foto)
        {
            if (foto == null || foto.Length == 0)
                return null;

            using (var memoryStream = new MemoryStream())
            {
                await foto.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }

        public async Task<string> GuardarFotoAsync(
            byte[] fotoBytes,
            string nombreOriginal,
            string carpeta
        )
        {
            if (fotoBytes == null)
                return null;

            string nombreArchivo = Guid.NewGuid().ToString() + "_" + nombreOriginal;

            string path = Path.Combine(this.hostEnvironment.WebRootPath, carpeta, nombreArchivo);

            await System.IO.File.WriteAllBytesAsync(path, fotoBytes);

            return $"/{carpeta}/{nombreArchivo}";
        }

        public async Task<string> GuardarFotoDesdeBase64Async(
            string base64,
            string nombreOriginal,
            string carpeta
        )
        {
            if (string.IsNullOrEmpty(base64))
                return null;

            // Eliminar el prefijo data:image/png;base64, si viene incluido
            if (base64.Contains(","))
                base64 = base64.Split(',')[1];

            byte[] fotoBytes = Convert.FromBase64String(base64);
            return await GuardarFotoAsync(fotoBytes, nombreOriginal, carpeta);
        }

        public async Task<string> GuardarFotoWebpAsync(
            byte[] fotoBytes,
            string nombreOriginal,
            string carpeta,
            int maxWidth = 800,
            int quality = 80
        )
        {
            if (fotoBytes == null)
                return null;

            using var inputStream = new MemoryStream(fotoBytes);
            using var image = await Image.LoadAsync(inputStream);

            // Redimensiona manteniendo proporción si supera el ancho máximo
            if (image.Width > maxWidth)
                image.Mutate(x => x.Resize(maxWidth, 0));

            // Nombre con extensión .webp
            string nombreArchivo =
                Guid.NewGuid().ToString()
                + "_"
                + Path.GetFileNameWithoutExtension(nombreOriginal)
                + ".webp";
            string path = Path.Combine(this.hostEnvironment.WebRootPath, carpeta, nombreArchivo);

            var encoder = new WebpEncoder { Quality = quality };

            await image.SaveAsync(path, encoder);

            return $"/{carpeta}/{nombreArchivo}";
        }

        //en wwwroot no
        public async Task<string> GuardarFotoAsyncv2(
            byte[] fotoBytes,
            string nombreOriginal,
            string carpeta
        )
        {
            if (fotoBytes == null)
                return null;

            string nombreArchivo = Guid.NewGuid().ToString() + "_" + nombreOriginal;

            // Apunta a la raíz del proyecto, no a wwwroot
            string path = Path.Combine(
                this.hostEnvironment.ContentRootPath,
                carpeta,
                nombreArchivo
            );

            // Asegurarse de que la carpeta existe
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            await System.IO.File.WriteAllBytesAsync(path, fotoBytes);
            return $"/{carpeta}/{nombreArchivo}";
        }
    }
}
