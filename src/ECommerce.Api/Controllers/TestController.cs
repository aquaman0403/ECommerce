using ECommerce.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/test")]
public class TestController(ILogger<TestController> logger, ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        logger.LogInformation("Get called");
        var userId = currentUserService.UserId;
        return Ok(userId);
    }
}