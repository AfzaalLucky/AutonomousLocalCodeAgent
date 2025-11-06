using Microsoft.AspNetCore.Mvc;

namespace BuggyCode.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {
        // GET api/hello
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello from .NET Core Web API!");
        }

        // GET api/hello/{name}
        [HttpGet("{name}")]
        public IActionResult GetByName(string name)
        {
            return Ok($"Hello, {name}!");
        }

        // POST api/hello
        [HttpPost]
        public IActionResult Post([FromBody] string message)
        {
            return Ok($"You posted: {message}");
        }
    }
}
