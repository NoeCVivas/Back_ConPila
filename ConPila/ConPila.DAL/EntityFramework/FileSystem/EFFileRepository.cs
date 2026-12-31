using ConPila.DAL.interfaces.FileSystem;
using ConPila.DAL.EntityFramework;
using ConPila.Domain.FileSystem;
using Microsoft.EntityFrameworkCore;

namespace ConPila.DAL.EntityFramework.FileSystem;


public class EFFileRepository : IFileRepository
{
    private ConPilaDbContext dbContext;

    public EFFileRepository(ConPilaDbContext context)
    {
        this.dbContext = context;
    }

    public async Task<ConPila.Domain.FileSystem.File?> GetById(long id)
    {
        ConPila.Domain.FileSystem.File? file = await this.dbContext.Files.FindAsync(id);

        return file;
    }

    public async Task<ConPila.Domain.FileSystem.File?> GetByName(string name)
    {
        List<ConPila.Domain.FileSystem.File> files = await this.dbContext.Files.Where(file => file.FileName.Trim().ToUpper().Equals(name.Trim().ToUpper())).ToListAsync();

        if (files != null && files.Count > 0) return files[0];
       
        return null;
    }
}