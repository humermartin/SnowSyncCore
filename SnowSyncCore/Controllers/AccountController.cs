using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SnowSyncCore.AppSettingModels;
using SnowSyncCore.Authentication;
using SnowSyncCore.Models;
using SnowSyncCore.ViewModels;

namespace SnowSyncCore.Controllers
{
    public class AccountController : Controller
    {
        private readonly IOptions<DomainSettings> options;

        public AccountController(IOptions<DomainSettings> config)
        {
            this.options = config;
        }

        [Route("logout")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// GET: /Account/Login 
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        /// <summary>
        /// Try to login the user
        /// </summary>
        /// <param name="model"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
#pragma warning disable 1998
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
#pragma warning restore 1998
        {
            AdAuthenticationService authService = new AdAuthenticationService();

            var authResult = authService.SignIn(model.UserName, model.Password, HttpContext, options);

            if (authResult.IsSuccess)
            {
                // we are in!
                if (string.IsNullOrEmpty(returnUrl))
                {
                    return RedirectToAction("Index", "Home");
                }
                return Redirect(returnUrl);
            }
            
            ModelState.AddModelError("", authResult.ErrorMessage);
            return View(model);
        }
    }
}
