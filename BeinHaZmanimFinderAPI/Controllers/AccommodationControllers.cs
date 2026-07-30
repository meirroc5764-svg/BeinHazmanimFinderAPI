using BeinHaZmanimFinderAPI.Model;
using BeinHaZmanimFinderAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BeinHaZmanimFinderAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccommodationControler : ControllerBase
    {
        private IAccommodation _accommodation;

        public AccommodationControler(IAccommodation accommodation)
        {
            _accommodation = accommodation;
        }

        [HttpGet("api/accommodations")]
        public async Task<ActionResult<IEnumerable<Accommodation>>> GetAllActivityPlace()
        {
            var alldata = await _accommodation.GetAllData();
            return Ok(alldata);
        }

        [HttpGet("api/accommodations/{id}")]
        public async Task<ActionResult<Accommodation>> GetActivityPlaceById(int id)
        {
            var alldata = await _accommodation.GetById(id);
            if (alldata == null)
            {
                return NotFound();
            }

            return Ok(alldata);
        }

        [HttpPost("api/accommodations")]
        public async Task<ActionResult<Accommodation>> CreateNewActivityPlace([FromBody] Accommodation accommodation)
        {
            var MyData = await _accommodation.CreateNew(accommodation);
            return Ok(MyData);
        }

        [HttpPut("api/accommodations/{id}")]
        public async Task<ActionResult<Accommodation>> UpdateActivityPlaceById(int id, [FromBody] Accommodation accommodation)
        {
            var alldata = await _accommodation.UpdateById(id, accommodation);
            if (alldata == null)
            {
                return NotFound();
            }

            return Ok(alldata);
        }

        [HttpDelete("api/accommodations/{id}")]
        public async Task<ActionResult> DeleteActivityPlaceById(int id)
        {
            var alldata = await _accommodation.DeleteById(id);
            if (alldata == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}