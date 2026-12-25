using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mufin.Api.Contracts.Authentication;
using Mufin.Application.Features.Authentication;

namespace Mufin.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly RegisterHandler _registerHandler;

        public AuthController(
            RegisterHandler registerHandler)
        {
            _registerHandler = registerHandler;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
        {
            var command = new RegisterCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password);

            int response = await _registerHandler.HandleAsync(command, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, response);

        }
    }
}
