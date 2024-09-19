using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly IDemoRepository _demoRepository;
        public DemoController(IDemoRepository demoRepository)
        {
            _demoRepository = demoRepository;
        }
        [Route("ProcessDemo")]
        [HttpPost]
        public async Task<IActionResult> ProcessDemo([FromBody] ConfirmDemo request)
        {
            if(request == null)
            {
                return BadRequest("Request cannot be null.");
            }
            try
            {
                var result = await _demoRepository.ConfirmDemo(request);

                if (result == null)
                {
                    return NotFound("Demo confirmation failed.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
