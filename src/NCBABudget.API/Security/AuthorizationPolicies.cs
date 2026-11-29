using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NCBABudget.API.Data;
using NCBABudget.API.Models;

namespace NCBABudget.API.Security;

public static class PolicyNames
{
    public const string RequireHeadOfCS = "RequireHeadOfCS";
    public const string RequireCommercialServices = "RequireCommercialServices";
    public const string RequireGroupDirector = "RequireGroupDirector";
    public const string RequireSystemAdmin = "RequireSystemAdmin";
    public const string RequireDepartmentParticipant = "RequireDepartmentParticipant";
    public const string RequireBudgetReviewerOrAbove = "RequireBudgetReviewerOrAbove";
}

public static class NcbaClaimTypes
{
    public const string AppUserId = "ncba:user_id";
    public const string AppRole = "ncba:role";
    public const string DepartmentId = "ncba:department_id";
    public const string DisplayName = "ncba:display_name";
}

public interface ICurrentUserService
{
    int? AppUserId { get; }
    string Email { get; }
    string DisplayName { get; }
    IReadOnlyCollection<AppRole> Roles { get; }
    IReadOnlyCollection<int> AuthorizedDepartmentIds { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(AppRole role);
    bool IsCommercialServices => IsInRole(AppRole.HeadOfCommercialServices) || IsInRole(AppRole.CommercialServicesOfficer);
    bool CanAccessDepartment(int departmentId);
    bool CanModifyDepartmentSubmission(int departmentId);
}

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public int? AppUserId
    {
        get
        {
            var raw = User?.FindFirstValue(NcbaClaimTypes.AppUserId);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    public string Email =>
        User?.FindFirstValue(ClaimTypes.Email)
        ?? User?.FindFirstValue("preferred_username")
        ?? User?.Identity?.Name
        ?? string.Empty;

    public string DisplayName =>
        User?.FindFirstValue(NcbaClaimTypes.DisplayName)
        ?? User?.FindFirstValue("name")
        ?? Email;

    public IReadOnlyCollection<AppRole> Roles =>
        User?.FindAll(NcbaClaimTypes.AppRole)
            .Select(c => Enum.TryParse<AppRole>(c.Value, out var r) ? (AppRole?)r : null)
            .Where(r => r.HasValue)
            .Select(r => r!.Value)
            .Distinct()
            .ToArray()
        ?? Array.Empty<AppRole>();

    public IReadOnlyCollection<int> AuthorizedDepartmentIds =>
        User?.FindAll(NcbaClaimTypes.DepartmentId)
            .Select(c => int.TryParse(c.Value, out var id) ? (int?)id : null)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray()
        ?? Array.Empty<int>();

    public bool IsInRole(AppRole role) => Roles.Contains(role);

    public bool CanAccessDepartment(int departmentId)
    {
        if (IsInRole(AppRole.HeadOfCommercialServices) ||
            IsInRole(AppRole.CommercialServicesOfficer) ||
            IsInRole(AppRole.GroupDirector))
        {
            return true;
        }

        return (IsInRole(AppRole.DepartmentHead) || IsInRole(AppRole.DepartmentalRepresentative))
               && AuthorizedDepartmentIds.Contains(departmentId);
    }

    public bool CanModifyDepartmentSubmission(int departmentId)
    {
        // Only that department's Head or Representative can create/edit its proposals;
        // Commercial Services and Group Directors have visibility without silent edit rights.
        return (IsInRole(AppRole.DepartmentHead) || IsInRole(AppRole.DepartmentalRepresentative))
               && AuthorizedDepartmentIds.Contains(departmentId);
    }
}

/// <summary>
/// Controlled development authentication handler used ONLY when Microsoft Entra ID
/// TenantId is unconfigured (placeholder) in Development. Resolves X-Dev-User-Email
/// against the ApplicationUsers & UserRoleAssignments tables in the database.
/// </summary>
public class DevHeaderAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "DevHeader";
    public const string HeaderName = "X-Dev-User-Email";

    private readonly ApplicationDbContext _db;

    public DevHeaderAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        ApplicationDbContext db)
        : base(options, logger, encoder, clock)
    {
        _db = db;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var email = Request.Headers[HeaderName].FirstOrDefault()?.Trim();
        if (string.IsNullOrWhiteSpace(email))
        {
            return AuthenticateResult.NoResult();
        }

        var user = await _db.ApplicationUsers
            .Include(u => u.RoleAssignments.Where(r => r.IsActive))
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && u.IsActive);

        if (user == null)
        {
            return AuthenticateResult.Fail($"Unknown or inactive user '{email}'.");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.EntraObjectId),
            new(ClaimTypes.Name, user.Email),
            new(ClaimTypes.Email, user.Email),
            new(NcbaClaimTypes.AppUserId, user.Id.ToString()),
            new(NcbaClaimTypes.DisplayName, user.DisplayName)
        };

        foreach (var assignment in user.RoleAssignments.Where(r => r.IsActive))
        {
            claims.Add(new Claim(NcbaClaimTypes.AppRole, assignment.Role.ToString()));
            if (assignment.DepartmentId.HasValue)
            {
                claims.Add(new Claim(NcbaClaimTypes.DepartmentId, assignment.DepartmentId.Value.ToString()));
            }
        }

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));
    }
}

public static class AuthorizationExtensions
{
    public static IServiceCollection AddNcbaAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyNames.RequireHeadOfCS, p =>
                p.RequireClaim(NcbaClaimTypes.AppRole, AppRole.HeadOfCommercialServices.ToString()));

            options.AddPolicy(PolicyNames.RequireCommercialServices, p =>
                p.RequireClaim(NcbaClaimTypes.AppRole,
                    AppRole.HeadOfCommercialServices.ToString(),
                    AppRole.CommercialServicesOfficer.ToString()));

            options.AddPolicy(PolicyNames.RequireGroupDirector, p =>
                p.RequireClaim(NcbaClaimTypes.AppRole, AppRole.GroupDirector.ToString()));

            options.AddPolicy(PolicyNames.RequireSystemAdmin, p =>
                p.RequireClaim(NcbaClaimTypes.AppRole, AppRole.SystemAdministrator.ToString()));

            options.AddPolicy(PolicyNames.RequireDepartmentParticipant, p =>
                p.RequireClaim(NcbaClaimTypes.AppRole,
                    AppRole.HeadOfCommercialServices.ToString(),
                    AppRole.CommercialServicesOfficer.ToString(),
                    AppRole.DepartmentHead.ToString(),
                    AppRole.DepartmentalRepresentative.ToString(),
                    AppRole.GroupDirector.ToString()));

            options.AddPolicy(PolicyNames.RequireBudgetReviewerOrAbove, p =>
                p.RequireClaim(NcbaClaimTypes.AppRole,
                    AppRole.HeadOfCommercialServices.ToString(),
                    AppRole.CommercialServicesOfficer.ToString(),
                    AppRole.GroupDirector.ToString()));
        });

        return services;
    }
}
