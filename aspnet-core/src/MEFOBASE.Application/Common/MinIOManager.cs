using System;
using System.IO;
using System.Threading.Tasks;
using Abp.Dependency;
using Amazon.S3;
using Amazon.S3.Model;
using MEFOBASE.Common.Dtos;
using MEFOBASE.ConfigModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace MEFOBASE.Common
{
    public class MinioManager : ITransientDependency
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;

        public MinioManager(IOptions<MinIOConfig> options)
        {
            var settings = options.Value;
            _bucketName = settings.BucketName;

            var s3Config = new AmazonS3Config
            {
                ServiceURL = settings.Endpoint,
                ForcePathStyle = true,
            };

            _s3Client = new AmazonS3Client(
                settings.AccessKey,
                settings.SecretKey,
                s3Config
            );
        }

        public async Task<FileMinIOResponseDto> UploadAsync(IFormFile file)
        {
            try
            {
                var key = $"{Guid.NewGuid()}"; // key duy nhất
                using var stream = file.OpenReadStream();
                var putRequest = new PutObjectRequest
                {
                    BucketName = _bucketName,
                    Key = key,
                    InputStream = stream,
                    ContentType = file.ContentType
                };

                var res = await _s3Client.PutObjectAsync(putRequest);
                return new FileMinIOResponseDto
                {
                    Key = key,
                    Extension = Path.GetExtension(file.FileName),
                    FilePath = $"{key}{Path.GetExtension(file.FileName)}",
                    Size = file.Length,
                    OriginalFilename = file.FileName,
                };
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public string GetPresignedUrl(string key, int expireMinutes = 5)
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = key, // 👈 phải truyền key được lưu khi upload
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes)
            };
            var url = _s3Client.GetPreSignedURL(request);
            // Nếu endpoint đang cấu hình là http:// mà URL trả về lại https:// -> ép lại
            if (_s3Client.Config.ServiceURL?.StartsWith("http://") == true && url.StartsWith("https://"))
            {
                url = "http://" + url.Substring("https://".Length);
            }
            return url;
        }
    }
}