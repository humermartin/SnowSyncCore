using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using SnowSyncCoreRepository.Data;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using SnowSyncCore.AppSettingModels;
using SnowSyncCoreRepository.Data.Models;

namespace SnowSyncCore.Authentication
{
    public class AdAuthenticationService
    {
       
        public AuthenticationResult SignIn(string username, string authentication, HttpContext context, IOptions<DomainSettings> options)
        { 
            ContextType authenticationType = ContextType.Domain;
            PrincipalContext principalContext = new PrincipalContext(authenticationType, options.Value.Domain, username, authentication);
               
            bool isAuthenticated = false;
            UserPrincipal userPrincipal = null;

            try
            {
                userPrincipal = UserPrincipal.FindByIdentity(principalContext, username);
                if (userPrincipal != null)
                {
                    isAuthenticated = principalContext.ValidateCredentials(username, authentication, ContextOptions.Negotiate);
                }
            }
            catch (Exception)
            {
                return new AuthenticationResult("Username or Password is not correct");
            }

            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var adUserContext = ctx.Principals.FirstOrDefault(p => p.UserName.ToLower().Equals(username.ToLower()));

                if (userPrincipal == null)
                {
                    return new AuthenticationResult("Username or Password is not correct");
                }

                if (userPrincipal.IsAccountLockedOut())
                {
                    // here can be a security related discussion wether it is worth 
                    // revealing this information. User is locked in Active Directory
                    return new AuthenticationResult("Your account is locked.");
                }

                if (userPrincipal.Enabled.HasValue && userPrincipal.Enabled.Value == false)
                {
                    // here can be a security related discussion weather it is worth 
                    // revealing this information
                    return new AuthenticationResult("Your account is disabled");
                }

                if (adUserContext != null && adUserContext.Active == false)
                {
                    return new AuthenticationResult("Your account is deactived.");
                }

                if (adUserContext == null)
                {
                    return new AuthenticationResult("Your account is not permitted.");
                }

                if (isAuthenticated)
                {
                    //user params
                    var claims = new List<Claim>
                    {
                        new Claim("http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider", "Active Directory"),
                        new Claim(ClaimTypes.Name, userPrincipal.SamAccountName),
                        new Claim(ClaimTypes.NameIdentifier, userPrincipal.SamAccountName),
                        new Claim(ClaimTypes.GivenName, userPrincipal.GivenName)
                    };

                    //role
                    string userPrincipalRole = string.Empty;
                    var ctxPrincipal = ctx.Principals.FirstOrDefault(p => p.UserName.ToLower().Equals(userPrincipal.SamAccountName.ToLower()));
                    if (ctxPrincipal != null)
                    {
                        ManagementRole userRole = ctx.ManagementRole.FirstOrDefault(r => r.Id == ctxPrincipal.RoleId);
                        if (userRole != null)
                        {
                            userPrincipalRole = userRole.RoleName;
                        }
                        claims.Add(new Claim(ClaimTypes.Role, userPrincipalRole));
                    }

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    context.SignInAsync(principal);
                }


            }


            return new AuthenticationResult();
        }

        
    }
}
