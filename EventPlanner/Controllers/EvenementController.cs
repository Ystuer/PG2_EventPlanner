using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Controllers
{
    [Route("api/evenementen")]
    [ApiController]
    public class EvenementController(IEvenementRepository repository) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<EvenementResponseContract>> CreateEvenement([FromBody] EvenementRequestContract contract)
        {
            var createdEvenement = await repository.CreateEvenement(contract);
            return CreatedAtAction(nameof(GetEvenement), new { id = createdEvenement.Id }, createdEvenement);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EvenementResponseContract>> GetEvenement([FromRoute] int id)
        {
            var foundEvenement = await repository.GetEvenement(id);
            return Ok(foundEvenement);
        }

        [HttpGet]
        public async Task<ActionResult<List<EvenementResponseContract>>> GetEvenementen()
        {
            var foundEvenementen = await repository.GetEvenementen();
            return Ok(foundEvenementen);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<EvenementResponseContract>> UpdateEvemenent([FromBody] EvenementRequestContract contract, [FromRoute] int id)
        {
            var updatedEvenement = await repository.UpdateEvenement(contract, id);
            return Ok(updatedEvenement);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvenement([FromRoute] int id)
        {
            await repository.DeleteEvenement(id);
            return Ok();
        }
    }
}
