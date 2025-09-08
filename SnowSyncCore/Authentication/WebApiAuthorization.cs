using System;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SnowSyncCoreRepository.Data;


namespace SnowSyncCore.Authentication
{
    [AttributeUsage(AttributeTargets.Class)]
    public class WebApiAuthorization : Attribute, IAuthorizationFilter
    {
       
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string authHeader = context.HttpContext.Request.Headers["Authorization"];
            if (authHeader != null && authHeader.StartsWith("Basic"))
            {
                //Extract credentials
                string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                Encoding encoding = Encoding.GetEncoding("iso-8859-1");
                string usernamePassword = encoding.GetString(Convert.FromBase64String(encodedUsernamePassword));

                int seperatorIndex = usernamePassword.IndexOf(':');

                var username = usernamePassword.Substring(0, seperatorIndex);
                var password = usernamePassword.Substring(seperatorIndex + 1);

                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    var foundCustomer = ctx.Customers.FirstOrDefault(c => c.SvcUsername.Equals(username) && c.SvcPassword.Equals(password));

                    if (foundCustomer != null)
                    {
                        if (foundCustomer.Active == false)
                        {
                            context.Result = new CustomUnauthorizedResult("Authorization failed. Customer is not activated.");
                        }
                    }
                    else
                    {
                        context.Result = new ForbidResult();
                    }
                }
                
            }
            else
            {
                // no authorization header
                context.Result = new ForbidResult();
            }
        }
    }
}
