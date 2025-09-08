using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using TamAccess.Base;
using TamLogging;

namespace TamAccess.Auth
{
    /// <summary>
    /// Authentication of users by password, supports TAM-specific GatewayServer authentication proxy.
    /// </summary>
    public class TamAuthentication
    {
        private static TamLog log = new TamLog { ApplicationName = "AUTH" };

        /// <summary>
        /// authenticate user by password
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="gatewayIpAddresses">optional, simple string containing CallingIP of EncodingContext</param>
        /// <returns></returns>
        /// <seealso cref="EncodeDecode"/>
        public AuthContext Authenticate(string username, string password, string gatewayIpAddresses)
        {
            return Authenticate(username, password, gatewayIpAddresses, HttpContext.Current.Request);
        }

        /// <summary>
        /// authenticate user by password
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="gatewayIpAddresses">optional, simple string containing CallingIP</param>
        /// <param name="request">request, may be provided by caller</param>
        /// <returns></returns>
        /// <seealso cref="Authenticate(string, string, string)"/>
        /// <seealso cref="EncodeDecode"/>
        public AuthContext Authenticate(string username, string password, string gatewayIpAddresses, HttpRequest request)
        {
            return Authenticate(username, password, gatewayIpAddresses, request.Params);
        }

        /// <summary>
        /// authenticate user by password
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <param name="gatewayIpAddresses"></param>
        /// <param name="reqParams">request params, may be provided by caller</param>
        /// <returns></returns>
        /// <seealso cref="Authenticate(string, string, string)"/>
        /// <seealso cref="EncodeDecode"/>
        public AuthContext Authenticate(string username, string password, string gatewayIpAddresses, NameValueCollection reqParams)
        {
            tamUmbenutzer user = null;
            try
            {
                var encDecCtx = EncodeDecode.ParseRequest(reqParams);
                log.Info("FallBackAuth: " + username + ", encDec=" + encDecCtx);

                if (!string.IsNullOrEmpty(encDecCtx.callIp) && !string.IsNullOrEmpty(encDecCtx.bereichId))
                {
                    try
                    {
                        if (!String.IsNullOrEmpty(gatewayIpAddresses) && gatewayIpAddresses.Contains(encDecCtx.callIp))
                        {
                            username = encDecCtx.username;
                            log.Info("found GatewayIpAddress: " + encDecCtx.callIp + " using: " + username + "/" + encDecCtx.password);
                        }
                        else
                        {
                            log.Info("not found in GatewayIpAddress: " + encDecCtx.callIp);
                        }
                    }
                    catch (Exception e)
                    {
                        log.Warn("parameter evaluation failed: " + e);
                    }
                }
                else
                {
                    log.Info("no parameter: callip=" + encDecCtx.callIp + ", bereich_id=" + encDecCtx.bereichId);
                }

                if (ValidateUsername(username, password, encDecCtx.password, out user))
                {
                    using (var tam = new Tam())
                    {
                        var benutzer = tam.GetBenutzerByUid(user.Login, !String.IsNullOrEmpty(encDecCtx.bereichId) ? Convert.ToInt32(encDecCtx.bereichId) : -1);
                        if (benutzer != null)
                        {
                            log.Info("authenticated: login=" + user.Login + ", benutzerId=" + benutzer.id + ":" + benutzer.uid);
                            return new AuthContext(user, benutzer);
                        }
                        else
                        {
                            log.Warn("authenticated: failed to initialize Benutzer for login=" + user.Login
                                + ", benutzerId=" + (benutzer != null ? "" + benutzer.id + ":" + benutzer.uid : "null"));
                        }
                    }
                }
                else
                {
                    log.Info("authentication failed for: " + username);
                    return null;
                }
            }
            catch (Exception e)
            {
                log.Warn("authentication failed: " + e);
            }
            return null;
        }

        public bool ValidateUsername(string username, string password, string tamPassword, out tamUmbenutzer umbenutzer)
        {
            umbenutzer = null;
            if (username == null || (password == null && tamPassword == null)) return false;

            tamUmbenutzer db_umbenutzer;
            using (var tam = new Tam())
            { 
                if (!String.IsNullOrEmpty(tamPassword))
                {
                    // TAM Gateway Login - User case insentitive:
                    db_umbenutzer = tam.Context.tamUmbenutzer.FirstOrDefault(item => item.Username.ToLower() == username.ToLower());
                }
                else
                {
                    db_umbenutzer = tam.Context.tamUmbenutzer.FirstOrDefault(item => item.Username == username);
                }
                if (db_umbenutzer == null) throw new ArgumentException("specified login not found. Parameter name 'login'");
                return ValidateLogin(db_umbenutzer.Login, password, tamPassword, out umbenutzer);
            }
        }

        public bool ValidateLogin(Guid uid, string password, out tamUmbenutzer umbenutzer)
        {
            umbenutzer = null;
            using (var tam = new Tam())
            {
                tamUmbenutzer db_umbenutzer = tam.Context.tamUmbenutzer.FirstOrDefault(item => item.UID == uid);
                if (db_umbenutzer == null) throw new ArgumentException("specified login not found. Parameter name 'login'");
                return ValidateLogin(db_umbenutzer.Login, password, string.Empty, out umbenutzer);
            }
        }

        public bool ValidateLogin(string login, string password, string tamPassword, out tamUmbenutzer umbenutzer)
        {
            umbenutzer = null;
            if (login == null || (password == null && tamPassword == null)) return false;

            using (var tam = new Tam())
            {
                tamUmbenutzer db_umbenutzer = tam.Context.tamUmbenutzer.FirstOrDefault(b => !b.gesperrt && b.Login.Trim().Equals(login.Trim(), StringComparison.CurrentCultureIgnoreCase));
                if (db_umbenutzer == null) throw new ArgumentException("specified user not found. Parameter name 'username'");
                return internal_user_validation(db_umbenutzer, password, tamPassword, out umbenutzer);
            }
        }

        private static bool internal_user_validation(tamUmbenutzer db_umbenutzer, string password, string tamPassword, out tamUmbenutzer umbenutzer)
        {
            bool result = false;
            umbenutzer = null;
            if (String.IsNullOrWhiteSpace(db_umbenutzer.webshop_password) && String.IsNullOrWhiteSpace(password))
            {
                umbenutzer = db_umbenutzer;
                result = true;
            }
            else
            {
                // Check TAM-Password Logic first:
                if (!String.IsNullOrEmpty(db_umbenutzer.Password) && db_umbenutzer.Password.Equals(tamPassword, StringComparison.CurrentCultureIgnoreCase))
                {
                    umbenutzer = db_umbenutzer;
                    result = true;
                }

                if (!String.IsNullOrEmpty(db_umbenutzer.webshop_password) && db_umbenutzer.webshop_password.Equals(
                        password, StringComparison.CurrentCulture))
                {
                    umbenutzer = db_umbenutzer;
                    result = true;
                }
            }
            return result;
        }
    }

    [Serializable]
    public class AuthContext
    {
        public AuthContext(tamUmbenutzer umb, tamBenutzer tamb)
        {
            benutzer = tamb;
            umbenutzer = umb;
        }
        public readonly tamBenutzer benutzer;
        public readonly tamUmbenutzer umbenutzer;
    }
}
