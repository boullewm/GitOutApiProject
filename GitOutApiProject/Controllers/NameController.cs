using Microsoft.AspNetCore.Mvc;

namespace GitOutApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NameController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { name = "William Boulle" });
        }
    }
}