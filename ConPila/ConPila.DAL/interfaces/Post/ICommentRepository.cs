using CommentEntity = ConPila.Domain.Post.Comment;

namespace ConPila.DAL.interfaces.Post;

public interface ICommentRepository
{
    Task<CommentEntity?> GetByIdAsync(long id);

    Task<IEnumerable<CommentEntity>> GetByPostIdAsync(
        long postId,
        int page,
        int size);

    Task<bool> Create(CommentEntity comment);

    Task Update(CommentEntity comment);

    Task Delete(CommentEntity comment);
}