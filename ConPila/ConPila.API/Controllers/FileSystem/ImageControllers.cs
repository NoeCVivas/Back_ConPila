using ConPila.DAL.interfaces;
using ConPila.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ConPila.API.Controllers;

[ApiController]
[Route("api/images")]
public class ImagesController : ControllerBase
{
    private readonly IUnitOfWork database;
    private readonly IWebHostEnvironment env;

    public ImagesController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
    {
        this.database = unitOfWork;
        this.env = env;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetImage(long id)
    {
        ConPila.Domain.FileSystem.File? file = await database.FileRepository.GetById(id);

        if (file is null)
            throw new BusinessNotFoundException("La imagen no existe en la base de datos.");

        FileStorageService fileStorage = new FileStorageService(env);
        var physicalPath = fileStorage.GetPhysicalPath(file.StoragePath);

        if (string.IsNullOrWhiteSpace(physicalPath) || !System.IO.File.Exists(physicalPath))
            throw new BusinessNotFoundException("No se encontró la imagen física.");

        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        return PhysicalFile(physicalPath, contentType);
    }
}