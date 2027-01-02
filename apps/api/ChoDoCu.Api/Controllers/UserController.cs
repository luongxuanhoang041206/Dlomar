// ChoDoCu.API/Controllers/UserController.cs
using ChoDoCu.Application.Features.Users.Commands.RegisterUser;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ChoDoCu.Api.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly RegisterUserHandler _registerHandler;

    public UserController(RegisterUserHandler registerHandler)
    {
        _registerHandler = registerHandler;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _registerHandler.HandleAsync(request, ct);
            return CreatedAtAction(nameof(Register), new { id = result.Id }, result);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new { errors });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { detail = ex.Message });
        }
    }
}
