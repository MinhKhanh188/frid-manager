using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using MEFOBASE.Common.Dto;
using MEFOBASE.Common.Dtos;
using MEFOBASE.ConfigModel;
using MEFOBASE.Dto;
using MEFOBASE.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MEFOBASE.Common
{
    public class FileMinIOAppService : MEFOBASEAppServiceBase
    {
        private readonly IAmazonS3 _s3Client;
        private readonly MinioManager _minio;

        public FileMinIOAppService(MinioManager minio)
        {
            _minio = minio;

        }

        public async Task<FileMinIOResponseDto> UploadFile(IFormFile file)
        {
            var res = await _minio.UploadAsync(file);
            return res;
        }

        public string GetPresignedUrl(string fileName)
        {
            return _minio.GetPresignedUrl(fileName, 60);
        }
    }
}
