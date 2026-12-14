using Microsoft.AspNetCore.Mvc;

namespace InstaConnect.Common.Presentation.Features.Controllers.Helpers;

public abstract class ApiController : ControllerBase
{
	public CreatedResult Created(object? value)
	{
		return Created((string?)null, value);
	}
}
