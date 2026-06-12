using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MEFOBASE.Common.Dto;
using MEFOBASE.Common.Dtos;
using MEFOBASE.ConfigModel;
using MEFOBASE.Dto;
using MEFOBASE.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MEFOBASE.Common
{
    public class FileAppService : MEFOBASEAppServiceBase, IFileAppService
    {
        private readonly ConfigOfSmartParking _ConfigOfSmartParking;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public FileAppService(ConfigOfSmartParking ConfigOfSmartParking, ITempFileCacheManager tempFileCacheManager)
        {
            _ConfigOfSmartParking = ConfigOfSmartParking;
            _tempFileCacheManager = tempFileCacheManager;
        }
        public virtual async Task<CreateOrEditFileAttachmentDto> UploadFile(IFormFile file)
        {
            return await SaveFile(file);
        }
        [DisableRequestSizeLimit]
        public virtual async Task<List<CreateOrEditFileAttachmentDto>> UploadMultiple(List<IFormFile> file)
        {
            var reponseUploadMultiFile = new List<CreateOrEditFileAttachmentDto>();
            foreach (IFormFile fileItem in file)
            {
                var item = await SaveFile(fileItem);
                reponseUploadMultiFile.Add(item);
            }
            return reponseUploadMultiFile;
        }
        private async Task<CreateOrEditFileAttachmentDto> SaveFile(IFormFile file)
        {
            var dateNow = DateTime.Now;
            var filePath = "uploads" + "/" + dateNow.Year + "/" + dateNow.Month + "/" + dateNow.Day;
            var uploadsFolder = Path.Combine(_ConfigOfSmartParking.PathUploadFile + "/", filePath);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            // Tạo đường dẫn file
            // Đuôi file
            string fileExtension = Path.GetExtension(file.FileName);
            // Tên file
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
            //Tên file mới
            var fileNameNew = fileNameWithoutExtension + "_" + new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds() + fileExtension;
            //Đường dẫn lưu file
            var filePathSave = Path.Combine(uploadsFolder, fileNameNew);
            //Lưu file
            using (var stream = new FileStream(filePathSave, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return new CreateOrEditFileAttachmentDto()
            {
                FileName = fileNameWithoutExtension,
                Extension = fileExtension,
                FilePath = filePath + "/" + fileNameNew,
                Size = file.Length
            };
        }

        public async Task<FileDto> PrepareDownloadFile(string filePath)
        {
            var file = new FileDto
            {
                FileToken = Guid.NewGuid().ToString(),
                FileName = Path.GetFileName(filePath),
                FileType = filePath.GetMimeType(),
            };
            filePath = Path.Combine(_ConfigOfSmartParking.PathUploadFile + "/", filePath);

            _tempFileCacheManager.SetFile(file.FileToken, await File.ReadAllBytesAsync(filePath));
            return file;
        }
        public async Task<string> ReadImageAsBase64Async(string filePath)
        {
            filePath = Path.Combine(_ConfigOfSmartParking.PathUploadFile, filePath);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Không tìm thấy file.", filePath);
            }

            var imageBytes = await File.ReadAllBytesAsync(filePath);
            return Convert.ToBase64String(imageBytes);
        }
        public async Task DeleteFiles(List<string> filePaths)
        {
            foreach (var path in filePaths)
            {
                var fullPath = Path.Combine(_ConfigOfSmartParking.PathUploadFile, path);
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
        }
    }
}
