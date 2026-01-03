using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Rapport;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Controllers
{
    [Route("api/rapporten")]
    [ApiController]
    public class RapportController(IRapportRepository repository) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<RapportRecord>>> GetRapport()
        {
            var results = await repository.GetRapport();
            return Ok(results);
        }
    }
}
