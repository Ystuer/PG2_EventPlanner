using EventPlanner.Audit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace EventPlanner.Controllers
{
    [Route("api/audit")]
    [ApiController]
    public class AuditController(IAuditRepository repository) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAuditResults([FromQuery] string? operation, [FromQuery] string? entity)
        {
            var logs = await repository.GetAuditResultsAsync(operation, entity);
            return Ok(logs);
        }
    }
}
