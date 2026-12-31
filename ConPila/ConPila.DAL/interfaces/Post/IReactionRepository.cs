using ReactionEntity = ConPila.Domain.Post.Reaction;
using ReactionTypeEntity = ConPila.Domain.Post.ReactionType;

namespace ConPila.DAL.interfaces.Post;

public interface IReactionRepository
{
    Task<ReactionEntity?> GetByUserAndPostAsync(
        long userId,
        long postId);

    Task<ReactionTypeEntity?> GetReactionTypeByIdAsync(int reactionTypeId);

    Task<int> CountByPostAndTypeAsync(
        long postId,
        int reactionTypeId);

    Task AddAsync(ReactionEntity reaction);

    Task DeleteAsync(ReactionEntity reaction);
}