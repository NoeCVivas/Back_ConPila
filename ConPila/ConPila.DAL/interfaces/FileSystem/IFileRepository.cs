using ConPila.Domain.FileSystem;

namespace ConPila.DAL.interfaces.FileSystem;

public interface IFileRepository
{
    Task<ConPila.Domain.FileSystem.File?> GetById(long id);
    
     Task<ConPila.Domain.FileSystem.File?> GetByName(string name);
}