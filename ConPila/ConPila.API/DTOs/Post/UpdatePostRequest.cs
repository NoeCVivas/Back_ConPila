using Microsoft.AspNetCore.Http;

namespace ConPila.API.DTOs.Post;

public class UpdatePostRequest
{
    public string? Body { get; set; }

    public IFormFile? File { get; set; }
}