namespace TareasApi.Models.Dto
{
    public class TareasPendientesDto
    {
        public string Usuario { get; set; } = string.Empty;
        public int TareasPendientes { get; set; }
        public int TareasVencidas { get; set; }
    }
}
