using ConPila.API.Utils;
using ConPila.DAL.interfaces;
using ConPila.Domain.Exceptions;
using ConPila.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConPila.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Admin")]
public class BanController : ControllerBase
{
    private readonly IUnitOfWork database;

    public BanController(IUnitOfWork database)
    {
        this.database = database;
    }

    // POST: api/ban
    [HttpPost]
    public async Task<IActionResult> CreateBan([FromBody] CreateBanRequest request)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Reason))
            throw new ValidationException("UserId y razón son obligatorios.");

        DateTime banDate = request.BanDate?.Date ?? DateTime.UtcNow.Date;
        DateTime unbanDate = request.UnbanDate?.Date ?? DateTime.UtcNow.Date.AddDays(7);

        if (unbanDate <= banDate)
            throw new ValidationException("La fecha de desban debe ser posterior a la fecha de ban.");

        var user = await database.UserRepository.GetByIdAsync(request.UserId);
        if (user == null || user.IsDeleted)
            throw new BusinessNotFoundException("Usuario no encontrado.");

        var activeBan = await database.BanRepository.GetActiveByUserIdAsync(request.UserId);
        if (activeBan != null)
            throw new BusinessConflictException("El usuario ya tiene un baneo activo.");

        var ban = new Ban
        {
            UserId = request.UserId,
            Reason = request.Reason.Trim(),
            BanDate = DateTime.SpecifyKind(banDate, DateTimeKind.Utc),
            UnbanDate = DateTime.SpecifyKind(unbanDate, DateTimeKind.Utc),
            RevokedAt = null
        };

        await database.BanRepository.AddAsync(ban);
        await database.SaveChangesAsync();

        return Ok(new ResponseDTO<object>
        {
            Success = true,
            Message = "Usuario baneado correctamente.",
            Code = StatusCodes.Status200OK,
            Payload = new
            {
                ban.Id,
                ban.UserId,
                ban.Reason,
                ban.BanDate,
                ban.UnbanDate
            }
        });
    }

    // DELETE: api/ban/user/{userId}
    [HttpDelete("user/{userId:long}")]
    public async Task<IActionResult> UnbanUser(long userId)
    {
        var ban = await database.BanRepository.GetActiveByUserIdAsync(userId);
        if (ban == null)
            throw new BusinessNotFoundException("El usuario no tiene un baneo activo.");

        ban.RevokedAt = DateTime.UtcNow;
        await database.BanRepository.Update(ban);
        await database.SaveChangesAsync();

        return Ok(new ResponseDTO<object>
        {
            Success = true,
            Message = "Usuario desbaneado correctamente.",
            Code = StatusCodes.Status200OK,
            Payload = null
        });
    }
}

public class CreateBanRequest
{
    public long UserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? BanDate { get; set; }
    public DateTime? UnbanDate { get; set; }
}