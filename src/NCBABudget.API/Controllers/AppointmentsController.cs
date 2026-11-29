using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCBABudget.API.Data;
using NCBABudget.API.DTOs;
using NCBABudget.API.Models;
using NCBABudget.API.Security;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/cycles/{cycleId:int}/[controller]")]
[Authorize(Policy = PolicyNames.RequireCommercialServices)]
public class AppointmentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AppointmentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Lists all appointments for a budget cycle (Finance Resource, Preparers, Delegates).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AppointmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAppointments(int cycleId)
    {
        var appts = await _db.RoleAppointments
            .Where(a => a.CycleId == cycleId)
            .Select(a => new AppointmentDto
            {
                Id = a.Id,
                CycleId = a.CycleId,
                UserId = a.UserId,
                UserName = a.UserName,
                UserEmail = a.UserEmail,
                Role = a.Role.ToString(),
                Scope = a.Scope,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                Status = a.Status.ToString(),
                AppointedBy = a.AppointedBy,
                ConfirmedAt = a.ConfirmedAt
            }).ToListAsync();

        return Ok(appts);
    }

    /// <summary>
    /// Head of Commercial Services appoints the Finance Resource or Preparer.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireHeadOfCS)]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAppointment(int cycleId, [FromBody] CreateAppointmentDto dto)
    {
        if (!Enum.TryParse<CycleRole>(dto.Role, true, out var role))
            return BadRequest(new { message = "Invalid role" });

        // Enforce maximum appointments from Concept Paper
        if (role == CycleRole.FinanceResource)
        {
            var count = await _db.RoleAppointments.CountAsync(a => a.CycleId == cycleId && a.Role == CycleRole.FinanceResource && a.Status == AppointmentStatus.Active);
            if (count >= 2) return BadRequest(new { message = "Maximum 2 Finance Resources (1 Primary, 1 Alternate) already appointed" });
        }
        else if (role == CycleRole.CommercialPreparer)
        {
            var count = await _db.RoleAppointments.CountAsync(a => a.CycleId == cycleId && a.Role == CycleRole.CommercialPreparer && a.Status == AppointmentStatus.Active);
            if (count >= 3) return BadRequest(new { message = "Maximum 3 Commercial Services preparers allowed" });
        }

        var appt = new RoleAppointment
        {
            CycleId = cycleId,
            UserId = dto.UserId,
            UserName = dto.UserName,
            UserEmail = dto.UserEmail,
            Role = role,
            Scope = dto.Scope ?? "All",
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = AppointmentStatus.Active,
            AppointedBy = User.Identity?.Name ?? "HeadCommercialServices",
            ConfirmedAt = DateTime.UtcNow
        };

        _db.RoleAppointments.Add(appt);
        await _db.SaveChangesAsync();

        return Ok(new AppointmentDto
        {
            Id = appt.Id,
            CycleId = appt.CycleId,
            UserId = appt.UserId,
            UserName = appt.UserName,
            UserEmail = appt.UserEmail,
            Role = appt.Role.ToString(),
            Scope = appt.Scope,
            StartDate = appt.StartDate,
            EndDate = appt.EndDate,
            Status = appt.Status.ToString(),
            AppointedBy = appt.AppointedBy,
            ConfirmedAt = appt.ConfirmedAt
        });
    }

    /// <summary>
    /// Revokes an appointment.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RevokeAppointment(int cycleId, int id)
    {
        var appt = await _db.RoleAppointments.FirstOrDefaultAsync(a => a.Id == id && a.CycleId == cycleId);
        if (appt == null) return NotFound();

        appt.Status = AppointmentStatus.Revoked;
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }
}
