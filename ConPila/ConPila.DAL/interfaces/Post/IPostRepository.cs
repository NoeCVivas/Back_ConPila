using PostEntity = ConPila.Domain.Post.Post;

namespace ConPila.DAL.interfaces.Post;

public interface IPostRepository
{
    Task<PostEntity?> GetByIdAsync(long id);

    Task<IEnumerable<PostEntity>> GetAllAsync(int page, int size);

    Task<IEnumerable<PostEntity>> GetByUserIdAsync(
        long userId,
        int page,
        int size);

    Task<bool> Create(PostEntity post);

    Task Update(PostEntity post);

    Task Delete(PostEntity post);
}