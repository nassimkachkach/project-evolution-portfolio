using System.Security.Claims;
using FinalProject.Entities;
using FinalProject.Exceptions;

namespace FinalProject.Services;

// "Who is calling the API right now?"
// The services ask this interface instead of trusting a userId sent by the client.
// (In Milestone 05 the client could send any "userId" - now it comes from the signed token.)
public interface ICurrentUserService
{
    int UserId { get; }
    string Username { get; }
    bool IsAdmin { get; }
}

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal User =>
        _httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal();

    public int UserId
    {
        get
        {
            string? value = User.FindFirstValue(AppClaims.UserId);
            if (!int.TryParse(value, out int id))
            {
                throw new UnauthorizedException("You must be logged in.");
            }

            return id;
        }
    }

    public string Username => User.FindFirstValue(AppClaims.Username) ?? "";

    public bool IsAdmin => User.IsInRole(Roles.Admin);
}
