using System.ComponentModel.DataAnnotations;

namespace TareasApi.Models.Dto
{
    public class UpdateTareaDto
    {
        [Required(ErrorMessage = "El título es obligatorio."), MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
        public string? Descripcion { get; set; }
        [Required]
        public int PrioridadId { get; set; }
        [Required]
        public int EstatusId { get; set; }
        [Required]
        public int UsuarioResponsableId { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaLimite { get; set; }
        public DateTime? FechaFinalizacion { get; set; }

    }
}
