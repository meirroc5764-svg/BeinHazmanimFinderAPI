using BeinHaZmanimFinderAPI.Model;
using BeinHaZmanimFinderAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BeinHaZmanimFinderAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ActivityPlaceController : ControllerBase
    {
        private IActivityPlace _activePlace;

        public ActivityPlaceController(IActivityPlace activePlace)
        {
            _activePlace = activePlace;
        }

        [HttpGet("api/accommodations")]
        public async Task<ActionResult<IEnumerable<ActivityPlace>>> GetAllActivityPlace()
        {
            var alldata = await _activePlace.GetAllData();
            return Ok(alldata);
        }

        [HttpGet("api/accommodations/{id}")]
        public async Task<ActionResult<ActivityPlace>> GetActivityPlaceById(int id)
        {
            var alldata = await _activePlace.GetById(id);
            if (alldata == null)
            {
                return NotFound();
            }

            return Ok(alldata);
        }

        [HttpPost("api/accommodations")]
        public async Task<ActionResult<ActivityPlace>> CreateNewActivityPlace([FromBody] ActivityPlace activityPlace)
        {
            var MyData = await _activePlace.CreateNew(activityPlace);
            return Ok(MyData);
        }
    }
}

