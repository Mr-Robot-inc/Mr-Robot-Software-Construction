using System.Security.Claims;
using CargoHub.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace CargoHub.Api.Auth;

public class PermissionFilter : IAsyncAuthorizationFilter
{
    private readonly AppDbContext _db;

    public PermissionFilter(AppDbContext db)
    {
        _db = db;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return;

        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
            return;

        var role = user.FindFirstValue("role");
        if (role == RoleSeeder.AdminRole)
            return;

        var resource = context.RouteData.Values["controller"]?.ToString()?.ToLowerInvariant();
        var method = context.HttpContext.Request.Method;

        var allowed = await _db.Permissions.AnyAsync(p =>
            p.Role.Name == role &&
            p.Resource == resource &&
            p.Method == method);

        if (!allowed)
            context.Result = new ForbidResult();
    }
}