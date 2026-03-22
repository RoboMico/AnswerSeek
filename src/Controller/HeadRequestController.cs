using Microsoft.AspNetCore.Mvc;

namespace AnswerSeek.Controller;

[ApiController]
[Route("/")]
public class HeadRequestController : ControllerBase
{
    [HttpHead]
    public IActionResult Head([FromQuery] int t)
    {
        // Console.WriteLine("head request");
        return Ok("hi");
    }
}