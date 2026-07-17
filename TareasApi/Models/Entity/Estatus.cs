using System.ComponentModel.DataAnnotations;

namespace TareasApi.Models.Entity
{
    public class Estatus
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Task> Tareas { get; set; } = new List<Task>();
    }
}
