using Microsoft.AspNetCore.Authorization;
using OPD.Domain.Constants;

namespace OPD.API.Security;

/// <summary>
/// Grants admin users all authorization requirements as a super-user shortcut.
/// </summary>
public sealed class AdminOverrideAuthorizationHandler : IAuthorizationHandler
{
    public Task HandleAsync(AuthorizationHandlerContext context)
    {
        if (context.User?.Identity?.IsAuthenticated == true && context.User.IsInRole(UserTypes.Admin))
        {
            foreach (var requirement in context.PendingRequirements.ToList())
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}