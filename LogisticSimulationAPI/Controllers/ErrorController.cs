using LogisticSimulationBusiness.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LogisticSimulationAPI.Controllers;

[ApiController]
public class ErrorController : ControllerBase
{
    [Route("error")]
    public IActionResult HandleError()
    {
        var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
        if (context == null)
            return StatusCode(500, new { message = "an unexpected error occurred." });

        var exception = context.Error;

        if (exception is DeliveryAssignmentException)
        {
            return Conflict(new { message = exception.Message });
        }
        
        return StatusCode(500, new { message = "an unexpected error occurred." });
    }
}