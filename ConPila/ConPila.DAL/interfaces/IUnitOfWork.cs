using ConPila.DAL.interfaces.Auth;
using ConPila.DAL.interfaces.FileSystem;
using ConPila.DAL.interfaces.Post;
using ConPila.DAL.interfaces.Security;
using ConPila.DAL.interfaces.Social;

namespace ConPila.DAL.interfaces;

public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);

    IUserRepository UserRepository { get; }

    IFileRepository FileRepository { get; }

    IImageRepository ImageRepository { get; }

    IPostRepository PostRepository { get; }

    ICommentRepository CommentRepository { get; }

    IReactionRepository ReactionRepository { get; }

    IFollowRepository FollowRepository { get; }

    IBanRepository BanRepository { get; }

    IFileRepository Files { get; }
}