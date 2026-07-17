using System.ComponentModel.DataAnnotations;

namespace TareasApi.Models.Entity
{
    public class Prioridad
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string Nombre { get; set; } = string.Empty;
    }
}
