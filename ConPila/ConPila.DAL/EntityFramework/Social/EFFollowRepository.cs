using ConPila.DAL.EntityFramework;
using ConPila.DAL.interfaces.Social;
using ConPila.Domain.Social;
using Microsoft.EntityFrameworkCore;

namespace ConPila.DAL.EntityFramework.Social;

public class EFFollowRepository : IFollowRepository
{
    private readonly ConPilaDbContext dbContext;

    public EFFollowRepository(ConPilaDbContext context)
    {
        dbContext = context;
    }

    public async Task<bool> ExistsAsync(
        long followerId,
        long followingId)
    {
        return await dbContext.Follows.AnyAsync(follow =>
            follow.Follower != null &&
            follow.Follower.Id == followerId &&
            follow.Following != null &&
            follow.Following.Id == followingId);
    }

    public async Task<IEnumerable<long>> GetFollowingIdsAsync(
        long followerId)
    {
        return await dbContext.Follows
            .Where(follow =>
                follow.Follower != null &&
                follow.Follower.Id == followerId &&
                follow.Following != null)
            .Select(follow => follow.Following!.Id)
            .ToListAsync();
    }

    public async Task AddAsync(Follow follow)
    {
        await dbContext.Follows.AddAsync(follow);
    }

    public async Task DeleteAsync(
        long followerId,
        long followingId)
    {
        Follow? follow = await dbContext.Follows
            .FirstOrDefaultAsync(f =>
                f.Follower != null &&
                f.Follower.Id == followerId &&
                f.Following != null &&
                f.Following.Id == followingId);

        if (follow != null)
            dbContext.Follows.Remove(follow);
    }
}