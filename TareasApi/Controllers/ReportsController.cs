using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasApi.DB;

namespace TareasApi.Controllers
{
    [ApiController]
    [Route("reports")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext dbContext;

        public ReportsController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("pending-tasks")]
        public IActionResult GetPendingTasks(
        [FromQuery] int? prioridadId,
        [FromQuery] int? usuarioId,
        [FromQuery] DateTime? fechaInicial,
        [FromQuery] DateTime? fechaFinal,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20
        ){
            int ESTATUS_PENDIENTE_ID = dbContext.Estatus.Where(e => e.Nombre == "Pendiente").Select(e => e.Id).FirstOrDefault();
            var query = dbContext.Task
                .Include(t => t.Prioridad)
                .Include(t => t.UsuarioResponsable)
                .Where(t => t.EstatusId == ESTATUS_PENDIENTE_ID)
                .AsQueryable();

            if (prioridadId.HasValue)
                query = query.Where(t => t.PrioridadId == prioridadId.Value);

            if (usuarioId.HasValue)
                query = query.Where(t => t.UsuarioResponsableId == usuarioId.Value);

            if (fechaInicial.HasValue)
                query = query.Where(t => t.FechaCreacion >= fechaInicial.Value.Date);

            if (fechaFinal.HasValue)
                query = query.Where(t => t.FechaCreacion <= fechaFinal.Value.Date.AddDays(1));

            var totalRegistros = query.Count();

            var tareasPendientes = query
                .OrderBy(t => t.FechaLimite)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Titulo,
                    t.Descripcion,
                    Prioridad = t.Prioridad!.Nombre,
                    UsuarioResponsable = t.UsuarioResponsable!.Nombre,
                    t.FechaLimite,
                    t.FechaCreacion
                })
                .ToList();

            var resultado = new
            {
                Page = page,
                PageSize = pageSize,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize),
                Data = tareasPendientes
            };

            return Ok(resultado);
        }
    }
}