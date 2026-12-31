using System.Security.Claims;
using ConPila.API.Utils;
using ConPila.DAL.interfaces;
using ConPila.Domain.Auth;
using ConPila.Domain.Exceptions;
using ConPila.Domain.Social;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConPila.API.Controllers.Social;

[ApiController]
[Route("api/follow")]
[Authorize]
public class FollowController : ControllerBase
{
    private readonly IUnitOfWork database;

    public FollowController(IUnitOfWork database)
    {
        this.database = database;
    }

    // POST /api/follow/{userId}
    [HttpPost("{userId:long}")]
    public async Task<IActionResult> FollowUser(long userId)
    {
        long followerId = GetAuthenticatedUserId();

        if (followerId == userId)
            throw new ValidationException("No podés seguirte a vos mismo.");

        User? follower = await database.UserRepository.GetByIdAsync(followerId);
        User? userToFollow = await database.UserRepository.GetByIdAsync(userId);

        if (follower == null || follower.IsDeleted || userToFollow == null || userToFollow.IsDeleted)
            throw new BusinessNotFoundException("Usuario no encontrado.");

        bool alreadyFollowing = await database.FollowRepository.ExistsAsync(followerId, userId);

        if (alreadyFollowing)
            throw new BusinessConflictException("Ya estás siguiendo a este usuario.");

        Follow follow = new Follow
        {
            Follower = follower,
            Following = userToFollow
        };

        await database.FollowRepository.AddAsync(follow);
        await database.SaveChangesAsync();

        return Ok(new ResponseDTO<object>
        {
            Success = true,
            Message = "Ahora seguís a este usuario.",
            Code = StatusCodes.Status200OK,
            Payload = new
            {
                followerId,
                followingId = userId
            }
        });
    }

    // DELETE /api/follow/{userId}
    [HttpDelete("{userId:long}")]
    public async Task<IActionResult> UnfollowUser(long userId)
    {
        long followerId = GetAuthenticatedUserId();

        bool isFollowing = await database.FollowRepository.ExistsAsync(followerId, userId);

        if (!isFollowing)
            throw new BusinessNotFoundException("No seguís a este usuario.");

        await database.FollowRepository.DeleteAsync(followerId, userId);
        await database.SaveChangesAsync();

        return Ok(new ResponseDTO<object>
        {
            Success = true,
            Message = "Dejaste de seguir a este usuario.",
            Code = StatusCodes.Status200OK,
            Payload = new
            {
                followerId,
                followingId = userId
            }
        });
    }

    // GET /api/follow/following
    [HttpGet("following")]
    public async Task<IActionResult> GetFollowingIds()
    {
        long followerId = GetAuthenticatedUserId();

        IEnumerable<long> followingIds = await database.FollowRepository
            .GetFollowingIdsAsync(followerId);

        return Ok(new ResponseDTO<IEnumerable<long>>
        {
            Success = true,
            Message = "OK",
            Code = StatusCodes.Status200OK,
            Payload = followingIds
        });
    }

    private long GetAuthenticatedUserId()
    {
        string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userIdClaim, out long userId))
            throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");

        return userId;
    }
}