using System.ComponentModel.DataAnnotations;
using System.Threading;

namespace TareasApi.Models.Entity
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public ICollection<Task> TareasAsignadas { get; set; } = new List<Task>();
    }
}
