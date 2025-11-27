using Microsoft.AspNetCore.Mvc;
using OnlineTraining.Api.PublicClasses;

namespace OnlineTraining.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : Controller
    {
        [HttpPost("UploadFile")]
        public IActionResult UploadFile(IFormFile file)
        {
            var uploadHandler = new UploadHandler();
            var result = uploadHandler.UploadAsync(file);
            return Ok(result);
        }
    }
}
