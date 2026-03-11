using BAL.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MRPharma.Models;
using DAL;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Microsoft.AspNetCore.Authorization;
using BAL.Reps;
using System.Net;

namespace MRPharma.Controllers
{
	[Authorize]
	public class AccountController : Controller
	{
		private readonly IUser _userservice;
		private readonly MRContext _context;
		private readonly IPasswordHashService _passwordHashService;

		public AccountController(IUser userservice,MRContext context,IPasswordHashService passwordHashService)
		{
			_userservice = userservice;
			_context = context;
            _passwordHashService = passwordHashService;
		}
		[AllowAnonymous]
		public ActionResult LogIn()
		{
			return View();
		}

		[AllowAnonymous]  //This attribute allows access to this action without requiring the user to be authenticated
        [HttpPost]
        public ActionResult LogIn(LogInModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = _userservice.GetUserByEmailAsync(model.Username).Result; //The .Result is used here to synchronously get the result from the asynchronous method (though it’s generally better to use await in asynchronous code). 
                    if (user != null)
                    {
                        bool isValid = _passwordHashService.VerifyPassword(user.Password, model.Password);

                        if (isValid)
                        {   //ClaimsIdentity is a class in .NET used to represent a user's identity, which contains a collection of claims (information about the user).
                            //CookieAuthenticationDefaults class, and it specifies that you're using cookie-based authentication.
                            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, model.Username) }, CookieAuthenticationDefaults.AuthenticationScheme);


                           // It creates a ClaimsPrincipal object using the identity.
                            var principle = new ClaimsPrincipal(identity);

                            //This line signs in the user by creating a cookie.
                            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principle);
                            HttpContext.Session.SetString("UserName", model.Username);
							HttpContext.Session.SetString("name", user.Name);
                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {
                            TempData["errorpassword"] = "Invalid Password";
                            return View(model);
                        }
                    }
                    else
                    {
                        TempData["errorusername"] = "Invalid UserName";
                        return View(model);
                    }

                }
                else
                {
                    return View(model);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public IActionResult LogOut()
		{
            //HttpContext.Session.Clear();
            //It tells ASP.NET Core to remove the authentication cookie so the user is no longer logged in.
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

           // This line gets all the names of the cookies that are currently stored in the browser and were sent to the server.
		   //Request.Cookies is like a dictionary of all cookies.
           //.Keys gets the names only(not the values).

            var storedcookies = Request.Cookies.Keys;
			foreach (var cokkie in storedcookies)
			{
				Response.Cookies.Delete(cokkie);
			}
			return RedirectToAction("LogIn", "Account");
		}


		[HttpGet]
		public IActionResult ChangePassword()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
		{
			if (ModelState.IsValid)
			{
				if (model.NewPassword != model.ConfirmNewPassword)
				{
					TempData["errorpassword"] = "Both the password and confirm password fields value must be matched";
					return View(model);
				}

				var username = HttpContext.User.Identity.Name;
				if (username == null)
				{
					TempData["error"] = "Not logged in";
					return View(model);
				}

				var user = await _userservice.GetUserByEmailAsync(username);
				if (user == null)
				{
					TempData["error"] = "User not found.";
					return View(model);
				}
                //var current = _passwordHashService.HashPassword(model.CurrentPassword);
                if (!_passwordHashService.VerifyPassword(user.Password, model.CurrentPassword))
                {
					TempData["errorpassword"] = "Invalid current password.Please enter a valid password.";
					return View(model);
				}

				await _userservice.ChangePasswordAsync(user.Id, user.Password, model.NewPassword);

				TempData["success"] = "Your Password changed successfully";
				return RedirectToAction("Index", "Home");
			}

			return View(model);
		}

		[AllowAnonymous]
		[HttpGet]
		public IActionResult ForgotPassword()
		{
			return View();
		}

		
	}
}
