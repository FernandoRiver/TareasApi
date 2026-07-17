using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareasApi.Models.Entity
{
    public class Task
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Titulo { get; set; }

        public string? Descripcion { get; set; }

        public int PrioridadId { get; set; }
        public int EstatusId { get; set; }
        public int UsuarioResponsableId { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public bool Eliminado { get; set; } = false;
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public DateTime? FechaLimite { get; set; }

        [ForeignKey(nameof(PrioridadId))]
        public Prioridad? Prioridad { get; set; }

        [ForeignKey(nameof(EstatusId))]
        public Estatus? Estatus { get; set; }

        [ForeignKey(nameof(UsuarioResponsableId))]
        public Usuario? UsuarioResponsable { get; set; }
    }
}