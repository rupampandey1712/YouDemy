using Microsoft.AspNetCore.Mvc;
using YoudemyBackend.DTOs.YouTube;
using YoudemyBackend.Services;

namespace YoudemyBackend.Controllers
{
    [ApiController]
    [Route("api/youtube")]
    public class YouTubeController : ControllerBase
    {
        private readonly YouTubeService _yt;

        public YouTubeController(YouTubeService yt)
        {
            _yt = yt;
        }

        [HttpPost("metadata")]
        public async Task<IActionResult> Metadata(YouTubeMetadataRequest req)
        {
            var res = await _yt.GetMetadataAsync(req);
            return Ok(res);
        }
    }
}
