using Microsoft.AspNetCore.Mvc;
using Registration.Domain.Entities;
using Registration.Application.DTOs;
using Registration.Application.Services;
using System.Threading.Tasks;

namespace Registration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JourneyController : ControllerBase
    {
        private readonly IJourneyService _journeyService;

        public JourneyController(IJourneyService journeyService)
        {
            _journeyService = journeyService;
        }

        // GET: api/Journey
        [HttpGet]
        public async Task<IActionResult> GetAllJourneys()
        {
            var journeys = await _journeyService.GetAllJourneysAsync();
            return Ok(journeys);
        }

        // GET: api/Journey/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetJourneyById(int id)
        {
            var journey = await _journeyService.GetJourneyByIdAsync(id);
            if (journey == null)
                return NotFound();
            return Ok(journey);
        }

        // POST: api/Journey
        [HttpPost]
        public async Task<IActionResult> CreateJourney([FromBody] JourneyDTO journeyDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdJourney = await _journeyService.AddJourneyAsync(journeyDto);
            return CreatedAtAction(nameof(GetJourneyById), new { id = createdJourney.JourneyId }, createdJourney);
        }

        // PUT: api/Journey/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJourney(int id, [FromBody] JourneyDTO journeyDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedJourney = await _journeyService.UpdateJourneyAsync(id, journeyDto);
            if (updatedJourney == null)
                return NotFound();

            return Ok(updatedJourney);
        }

        // DELETE: api/Journey/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJourney(int id)
        {
            var isDeleted = await _journeyService.DeleteJourneyAsync(id);
            if (!isDeleted)
                return NotFound();

            return NoContent();
        }
    }
} 