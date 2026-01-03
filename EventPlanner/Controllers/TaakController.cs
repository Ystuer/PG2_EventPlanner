using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Controllers
{
    [Route("api/taken")]
    [ApiController]
    public class TaakController(ITaakRepository repository) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<TaakResponseContract>> CreateTaak([FromBody] TaakRequestContract contract)
        {
            var createdTaak = await repository.CreateTaak(contract);
            return CreatedAtAction(nameof(GetTaak), new { id = createdTaak.Id }, createdTaak);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaakResponseContract>> GetTaak([FromRoute] int id)
        {
            var foundTaak = await repository.GetTaak(id);
            return Ok(foundTaak);
        }

        [HttpGet]
        public async Task<ActionResult<List<TaakResponseContract>>> GetTaken()
        {
            var foundTaken = await repository.GetTaken();
            return Ok(foundTaken);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<TaakResponseContract>> UpdateTaak([FromBody] TaakRequestContract contract, [FromRoute] int id)
        {
            var updatedtaak = await repository.UpdateTaak(contract, id);
            return Ok(updatedtaak);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaak([FromRoute] int id)
        {
            await repository.DeleteTaak(id);
            return Ok();
        }
    }
}
