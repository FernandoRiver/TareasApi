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
        public IActionResult GetPendingTasks()
        {
            var resumen = dbContext.TareasPendientes
                .FromSqlRaw("EXEC sp_GetPendingTasks")
                .ToList();

            return Ok(resumen);
        }
    }
}