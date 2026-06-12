using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace MEFOBASE.Web.Authentication.JwtBearer
{
    public class AsyncJwtBearerOptions : JwtBearerOptions
    {
        public readonly List<IAsyncSecurityTokenValidator> AsyncSecurityTokenValidators;

        private readonly MEFOBASEAsyncJwtSecurityTokenHandler _defaultAsyncHandler = new MEFOBASEAsyncJwtSecurityTokenHandler();

        public AsyncJwtBearerOptions()
        {
            AsyncSecurityTokenValidators = new List<IAsyncSecurityTokenValidator>() { _defaultAsyncHandler };
        }
    }

}
