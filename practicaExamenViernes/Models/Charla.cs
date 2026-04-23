using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace practicaExamenViernes.Models
{
    [Table("CHARLASALUMNOS")]
    public class Charla
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("Titulo")]
        [MaxLength(200)]
        public string Titulo { get; set; }

        [Column("Descripcion")]
        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Column("Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column("ImagenUrl")]
        public string ImagenUrl { get; set; }

        [Column("IdUsuario")]
        public int? IdUsuario { get; set; }
    }
}