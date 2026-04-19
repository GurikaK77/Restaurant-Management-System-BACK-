using Microsoft.AspNetCore.Http;
using Restaurant_Reservation_System.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace Restaurant_Reservation_System.Service
{
    public class ImageService : IImageService
    {
        public async Task<string?> SaveImageAsync(IFormFile? image, string folderName, string webRootPath)
        {
            if (image == null || image.Length == 0)
                return null;

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
            string extension = Path.GetExtension(image.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new Exception("Only .jpg, .jpeg, .png and .webp files are allowed.");

            string uploadsFolder = Path.Combine(webRootPath, "uploads", folderName);

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/uploads/{folderName}/{uniqueFileName}"; 
        }

        public Task DeleteImage(string? imagePath, string webRootPath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return Task.CompletedTask;

            string fullPath = Path.Combine(
                webRootPath,
                imagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
    // ეს კოდი ქმნის ImageService კლასს, რომელიც პასუხისმგებელია სურათების ატვირთვასა და წაშლაზე.
    // SaveImageAsync მეთოდი ამოწმებს სურათის ვალიდურობას (.jpg, .jpeg, .png, .webp),
    // ქმნის uploads ფოლდერში შესაბამის საქაღალდეს და ინახავს ფაილს უნიკალური სახელით.
    // ბოლოს აბრუნებს სურათის მისამართს (URL-ს).

    // DeleteImage მეთოდი შლის უკვე შენახულ სურათს დისკიდან,
    // თუ imagePath არსებობს და ფაილი რეალურად მოიძებნა.
    // გამოიყენება ფაილების მართვისთვის (upload/delete სისტემაში).
}
