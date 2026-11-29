using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;

namespace NCBABudget.API.Security;

/// <summary>
/// Enriches a verified Microsoft Entra ID ClaimsPrincipal with server-side
/// ApplicationUser ID, AppRoles, and AuthorizedDepartmentIds from SQL Server.
/// Never trusts client-supplied role or department claims.
/// </summary>
public class EntraClaimsTransformation : IClaimsTransformation
{
    private readonly ApplicationDbContext _db;

    public EntraClaimsTransformation(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true)
            return principal;

        // Skip if already enriched by DevHeaderAuthHandler or previous pass
        if (principal.HasClaim(c => c.Type == NcbaClaimTypes.AppUserId))
            return principal;

        var oid = principal.FindFirstValue("http://schemas.microsoft.com/identity/claims/objectidentifier")
                  ?? principal.FindFirstValue("oid");
        var email = principal.FindFirstValue("preferred_username")
                    ?? principal.FindFirstValue(ClaimTypes.Email)
                    ?? principal.FindFirstValue("upn");

        if (string.IsNullOrWhiteSpace(oid) && string.IsNullOrWhiteSpace(email))
            return principal;

        var user = await _db.ApplicationUsers
            .Include(u => u.RoleAssignments.Where(r => r.IsActive))
            .FirstOrDefaultAsync(u =>
                u.IsActive &&
                ((!string.IsNullOrEmpty(oid) && u.EntraObjectId == oid) ||
                 (!string.IsNullOrEmpty(email) && u.Email.ToLower() == email.ToLower())));

        if (user == null)
            return principal;

        var clone = principal.Clone();
        var identity = (ClaimsIdentity)clone.Identity!;
        identity.AddClaim(new Claim(NcbaClaimTypes.AppUserId, user.Id.ToString()));
        identity.AddClaim(new Claim(NcbaClaimTypes.DisplayName, user.DisplayName));

        foreach (var assignment in user.RoleAssignments.Where(r => r.IsActive))
        {
            identity.AddClaim(new Claim(NcbaClaimTypes.AppRole, assignment.Role.ToString()));
            if (assignment.DepartmentId.HasValue)
            {
                identity.AddClaim(new Claim(NcbaClaimTypes.DepartmentId, assignment.DepartmentId.Value.ToString()));
            }
        }

        return clone;
    }
}
