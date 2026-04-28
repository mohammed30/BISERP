using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BIS_ERP.Shared.Infrastructure.Services;

public interface IFileService
{
    Task<string> UploadFileAsync(IFormFile file, string folder);
    void DeleteFile(string filePath);
}

public class FileService : IFileService
{
    private readonly string _rootPath;

    public FileService()
    {
        _rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        if (!Directory.Exists(_rootPath)) Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> UploadFileAsync(IFormFile file, string folder)
    {
        var targetFolder = Path.Combine(_rootPath, folder);
        if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(targetFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Path.Combine("uploads", folder, fileName).Replace("\\", "/");
    }

    public void DeleteFile(string filePath)
    {
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath);
        if (File.Exists(fullPath)) File.Delete(fullPath);
    }
}
