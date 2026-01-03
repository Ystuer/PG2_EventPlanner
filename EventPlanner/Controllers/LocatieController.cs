using EventPlanner.Contracts.RequestContracts;
using EventPlanner.Contracts.ResponseContracts;
using EventPlanner.Persistence.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Controllers
{
    [Route("api/locaties")]
    [ApiController]
    public class LocatieController(ILocatieRepository repository) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<LocatieResponseContract>> CreateLocatie([FromBody] LocatieRequestContract contract)
        {
            var createdLocation = await repository.CreateLocatie(contract);
            return CreatedAtAction(nameof(GetLocatie), new { id = createdLocation.Id }, createdLocation);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LocatieResponseContract>> GetLocatie([FromRoute] int id)
        {
            var foundLocatie = await repository.GetLocatieById(id);
            return Ok(foundLocatie);
        }

        [HttpGet]
        public async Task<ActionResult<List<LocatieResponseContract>>> GetLocaties()
        {
            var foundLocaties = await repository.GetLocaties();
            return Ok(foundLocaties);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLocatie([FromRoute] int id)
        {
            await repository.DeleteLocatie(id);
            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<LocatieResponseContract>> UpdateLocatie([FromBody] LocatieRequestContract contract, [FromRoute] int id)
        {
            var updatedLocatie = await repository.UpdateLocatie(contract, id);
            return Ok(updatedLocatie);
        }
    }
}
