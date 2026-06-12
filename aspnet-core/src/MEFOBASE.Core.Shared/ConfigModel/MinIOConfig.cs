using System;
using System.Collections.Generic;
using System.Text;

namespace MEFOBASE.ConfigModel
{
    public class MinIOConfig
    {
        public string Endpoint { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string BucketName { get; set; }
    }
}
