using GisApi.Models;
using GisApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Route("api/gis")]
    [ApiController]
    public class DistrictController : ControllerBase
    {
        private readonly DistrictService _districtService;

        public DistrictController(DistrictService districtService)
        {
            _districtService = districtService;
        }

        // GET: api/Districts/point?longitude=95.728382&latitude=35.308765
        [HttpGet("point")]
        public async Task<ActionResult<District>> GetDistrictByPoint(double longitude, double latitude)
        {
            var district = await _districtService.GetDistrictByPoint(longitude, latitude);
            if (district == null)
            {
                return NotFound();
            }
            return Ok(district);
        }
    }
}
