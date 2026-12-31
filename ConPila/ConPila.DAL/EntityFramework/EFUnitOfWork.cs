using ConPila.DAL.interfaces;
using ConPila.DAL.interfaces.Auth;
using ConPila.DAL.interfaces.FileSystem;
using ConPila.DAL.interfaces.Post;
using ConPila.DAL.interfaces.Security;
using ConPila.DAL.interfaces.Social;

using ConPila.DAL.EntityFramework.Auth;
using ConPila.DAL.EntityFramework.FileSystem;
using ConPila.DAL.EntityFramework.Post;
using ConPila.DAL.EntityFramework.Security;
using ConPila.DAL.EntityFramework.Social;

namespace ConPila.DAL.EntityFramework;

public class EFUnitOfWork(ConPilaDbContext context) : IUnitOfWork
{
    private readonly ConPilaDbContext _context = context;

    private IUserRepository? userRepository;

    public IUserRepository UserRepository
    {
        get
        {
            if (userRepository is null)
                userRepository = new EFUserRepository(_context);

            return userRepository;
        }
    }

    private IFileRepository? fileRepository;

    public IFileRepository FileRepository
    {
        get
        {
            if (fileRepository is null)
                fileRepository = new EFFileRepository(_context);

            return fileRepository;
        }
    }

    private IImageRepository? imageRepository;

    public IImageRepository ImageRepository
    {
        get
        {
            if (imageRepository is null)
                imageRepository = new EFImageRepository(_context);

            return imageRepository;
        }
    }

    private IPostRepository? postRepository;

    public IPostRepository PostRepository
    {
        get
        {
            if (postRepository is null)
                postRepository = new EFPostRepository(_context);

            return postRepository;
        }
    }

    private ICommentRepository? commentRepository;

    public ICommentRepository CommentRepository
    {
        get
        {
            if (commentRepository is null)
                commentRepository = new EFCommentRepository(_context);

            return commentRepository;
        }
    }

    private IReactionRepository? reactionRepository;

    public IReactionRepository ReactionRepository
    {
        get
        {
            if (reactionRepository is null)
                reactionRepository = new EFReactionRepository(_context);

            return reactionRepository;
        }
    }

    private IFollowRepository? followRepository;

    public IFollowRepository FollowRepository
    {
        get
        {
            if (followRepository is null)
                followRepository = new EFFollowRepository(_context);

            return followRepository;
        }
    }

    private IBanRepository? banRepository;

    public IBanRepository BanRepository
    {
        get
        {
            if (banRepository is null)
                banRepository = new EFBanRepository(_context);

            return banRepository;
        }
    }

    public IFileRepository Files => FileRepository;

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}