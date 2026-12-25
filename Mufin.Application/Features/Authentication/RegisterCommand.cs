namespace Mufin.Application.Features.Authentication
{
    public sealed record RegisterCommand(
        string FirstName,
        string LastName,
        string Email,
        string Password);
}
