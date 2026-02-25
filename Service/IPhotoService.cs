using WebDocTruyen.DTOs;

namespace WebDocTruyen.Service
{
    public interface IPhotoService
    {
        Task<PhotoUploadResult> AddPhotoAsync(IFormFile file, string folderName);
        Task<bool> DeletePhotoAsync(string publicId);
    }
}