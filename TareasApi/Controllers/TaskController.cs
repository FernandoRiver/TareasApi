using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TareasApi.DB;
using TareasApi.Models.Dto;
using TareasApi.Models.Entity;
using Task = TareasApi.Models.Entity.Task;

namespace TareasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        public TaskController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;            
        }
        [HttpGet]
        public IActionResult GetAllTareas(
        [FromQuery] int? prioridadId,
        [FromQuery] int? estatusId,
        [FromQuery] int? usuarioId,
        [FromQuery] DateTime? fechaInicial,
        [FromQuery] DateTime? fechaFinal,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20
        ){
            var query = dbContext.Task.AsQueryable();

            if (prioridadId.HasValue)
                query = query.Where(t => t.PrioridadId == prioridadId.Value);

            if (estatusId.HasValue)
                query = query.Where(t => t.EstatusId == estatusId.Value);

            if (usuarioId.HasValue)
                query = query.Where(t => t.UsuarioResponsableId == usuarioId.Value);

            if (fechaInicial.HasValue)
                query = query.Where(t => t.FechaCreacion >= fechaInicial.Value);

            if (fechaFinal.HasValue)
                query = query.Where(t => t.FechaCreacion <= fechaFinal.Value.Date.AddDays(1));

            var totalRegistros = query.Count();

            var tareas = query
                .OrderBy(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var resultado = new
            {
                Page = page,
                PageSize = pageSize,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize),
                Data = tareas
            };

            return Ok(resultado);
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetTareaById(int id)
        {
            var tarea = dbContext.Task.Find(id);

            if (tarea is null)
                return NotFound();
            return Ok(tarea);
        }

        [HttpPost]
        public IActionResult PostTarea(AddTareaDto addTareaDto) {
            var error = ValidarTarea(addTareaDto.Titulo, addTareaDto.UsuarioResponsableId, addTareaDto.FechaLimite, addTareaDto.PrioridadId, addTareaDto.EstatusId);
            if (error is not null)
                return BadRequest(error);

            var nuevaTarea = new Task() {
                Titulo = addTareaDto.Titulo,
                Descripcion = addTareaDto.Descripcion,
                PrioridadId = addTareaDto.PrioridadId,
                UsuarioResponsableId = addTareaDto.UsuarioResponsableId,
                FechaInicio = addTareaDto.FechaInicio,
                FechaLimite = addTareaDto.FechaLimite,
                EstatusId = addTareaDto.EstatusId,
            };
            dbContext.Task.Add(nuevaTarea);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetTareaById), new { id = nuevaTarea.Id }, nuevaTarea);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateTarea(int id, UpdateTareaDto updateTareaDto) {
            var tarea = dbContext.Task.Find(id);
            if (tarea is null)
                return NotFound();

            var error = ValidarTarea(updateTareaDto.Titulo, updateTareaDto.UsuarioResponsableId, updateTareaDto.FechaLimite, updateTareaDto.PrioridadId, updateTareaDto.EstatusId, id, tarea.FechaLimite); 
            if (error is not null)
                return BadRequest(error);

            tarea.Titulo = updateTareaDto.Titulo;
            tarea.Descripcion = updateTareaDto.Descripcion;
            tarea.PrioridadId = updateTareaDto.PrioridadId;
            tarea.EstatusId = updateTareaDto.EstatusId;
            tarea.UsuarioResponsableId = updateTareaDto.UsuarioResponsableId;
            tarea.FechaInicio = updateTareaDto.FechaInicio;
            tarea.FechaLimite = updateTareaDto.FechaLimite;
            tarea.FechaFinalizacion = updateTareaDto.FechaFinalizacion;

            dbContext.SaveChanges();

            return Ok(tarea);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteTarea(int id) {
            var tarea = dbContext.Task.Find(id);

            if (tarea is null) {
                return NotFound();
            }

            tarea.Eliminado = true;
            dbContext.SaveChanges();

            return Ok("Tarea Eliminada");
        }
        private string? ValidarTarea(string titulo, int usuarioResponsableId, DateTime? fechaLimite, int prioridadId, int estatusId, int? idExcluir = null, DateTime? fechaLimiteActual = null)
        {
            var fechaLimiteCambio = fechaLimiteActual is null || fechaLimite?.Date != fechaLimiteActual.Value.Date;

            if (fechaLimiteCambio && fechaLimite?.Date < DateTime.Today)
            {
                return "La fecha límite no puede ser menor a la fecha actual.";
            }

            var tituloDuplicado = dbContext.Task.Any(t =>
                (idExcluir == null || t.Id != idExcluir) &&
                t.UsuarioResponsableId == usuarioResponsableId &&
                t.Titulo == titulo);

            if (tituloDuplicado)
            {
                return "Ya existe una tarea con este título para este usuario.";
            }

            if (!dbContext.Usuarios.Any(u => u.Id == usuarioResponsableId))
            {
                return "El usuario responsable no existe.";
            }

            if (!dbContext.Prioridades.Any(p => p.Id == prioridadId))
            {
                return "La prioridad indicada no existe.";
            }

            if (!dbContext.Estatus.Any(e => e.Id == estatusId))
            {
                return "El estatus indicado no existe.";
            }

            return null; 
        }
    }
}
