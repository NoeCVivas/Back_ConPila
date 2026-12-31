using ConPila.Domain.Auth;
using ConPila.Domain.FileSystem;
using ConPila.Domain.Post;
using ConPila.Domain.Security;
using ConPila.Domain.Social;
using Microsoft.EntityFrameworkCore;
using ReactionEntity = ConPila.Domain.Post.Reaction;
using ReactionTypeEntity = ConPila.Domain.Post.ReactionType;

namespace ConPila.DAL.EntityFramework;

public class ConPilaDbContext(
    DbContextOptions<ConPilaDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<ConPila.Domain.Post.Post> Posts =>
        Set<ConPila.Domain.Post.Post>();

    public DbSet<Image> Images => Set<Image>();

    public DbSet<Follow> Follows => Set<Follow>();

    public DbSet<ConPila.Domain.FileSystem.File> Files =>
        Set<ConPila.Domain.FileSystem.File>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<ReactionEntity> Reactions => Set<ReactionEntity>();

    public DbSet<ReactionTypeEntity> ReactionTypes =>
        Set<ReactionTypeEntity>();

    public DbSet<Ban> Bans => Set<Ban>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(comment => comment.Id);

            entity.Property(comment => comment.Content)
                .IsRequired();

            entity.HasOne(comment => comment.User)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(comment => comment.Post)
                .WithMany()
                .HasForeignKey("PostId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReactionEntity>(entity =>
        {
            entity.HasKey(reaction => reaction.Id);

            entity.HasIndex(reaction => new
            {
                reaction.UserId,
                reaction.PostId
            }).IsUnique();

            entity.HasOne(reaction => reaction.User)
                .WithMany()
                .HasForeignKey(reaction => reaction.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(reaction => reaction.Post)
                .WithMany()
                .HasForeignKey(reaction => reaction.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(reaction => reaction.ReactionType)
                .WithMany(type => type.Reactions)
                .HasForeignKey(reaction => reaction.ReactionTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReactionTypeEntity>().HasData(
            new ReactionTypeEntity { Id = 1, Name = "Like" },
            new ReactionTypeEntity { Id = 2, Name = "Dislike" }
        );

        modelBuilder.Entity<Ban>(entity =>
        {
            entity.HasKey(ban => ban.Id);

            entity.Property(ban => ban.Reason)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasOne(ban => ban.User)
                .WithMany()
                .HasForeignKey(ban => ban.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(ban => ban.UserId);
        });
    }
}