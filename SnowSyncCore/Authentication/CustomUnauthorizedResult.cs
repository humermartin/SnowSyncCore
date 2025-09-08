using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SnowSyncCore.Authentication
{
    public class CustomUnauthorizedResult : JsonResult
    {
        public CustomUnauthorizedResult(string message) : base(new CustomError(message))
        {
            StatusCode = StatusCodes.Status401Unauthorized;
        }

        public CustomUnauthorizedResult(object value, object serializerSettings) : base(value, serializerSettings)
        {
        }
    }
}
