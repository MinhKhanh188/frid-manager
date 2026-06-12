using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MEFOBASE.Constant;

namespace MEFOBASE.Common
{
    public static class MimeHelper
    {
        private static readonly Dictionary<string, string> _mimeMappings = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
    {
        { ".pdf", MimeTypes.Pdf },
        { ".jpg", MimeTypes.Jpeg },
        { ".jpeg", MimeTypes.Jpeg },
        { ".png", MimeTypes.Png },
        { ".gif", MimeTypes.Gif },
        { ".docx", MimeTypes.Docx },
        { ".xlsx", MimeTypes.Xlsx },
        { ".csv", MimeTypes.Csv },
        { ".txt", MimeTypes.Txt },
        { ".zip", MimeTypes.Zip }
        // thêm tùy ý
    };

        public static string GetMimeType(this string filePath)
        {
            var extension = Path.GetExtension(filePath);
            return extension != null && _mimeMappings.TryGetValue(extension, out var mime)
                ? mime
                : "application/octet-stream"; // fallback nếu không biết
        }
    }
}
