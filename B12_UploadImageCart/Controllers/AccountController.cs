using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B12_UploadImageCart.Models;
using B12_UploadImageCart.ViewModel;
using B12_UploadImageCart.Identity;
using System.Web.Helpers;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;

namespace B12_UploadImageCart.Controllers
{
    public class AccountController : Controller
    {
        // GET: Register
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(Register regis)
        {
            if (ModelState.IsValid)
            {
                var appDbContext =new AppDbContext();
                var userStore=new AppUserStore(appDbContext);
                var userManager=new AppUserManager(userStore);
                var passwordHash=Crypto.HashPassword(regis.Password);
                var user = new AppUser()
                {
                    Email = regis.Email,
                    UserName=regis.Name,
                    PasswordHash = passwordHash,
                    City = regis.City,
                    Birthday = regis.Birthday,
                    Address = regis.Address,
                    PhoneNumber = regis.PhoneNumber,
                };
                IdentityResult result = userManager.Create(user);
                if (result.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Customer");
                    var authenManager=HttpContext.GetOwinContext().Authentication;
                    var userIdentity=userManager.CreateIdentity(user,DefaultAuthenticationTypes.ApplicationCookie);
                    authenManager.SignIn(new AuthenticationProperties(),userIdentity);
                }
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("New Error", "Invalid Data");
                return View();
            }
        }

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Login login)
        {
            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);
            var user = userManager.Find(login.Name, login.Password);
            if (user != null)
            {
                // Tạo xác thực cho người dùng
                var authenManager = HttpContext.GetOwinContext().Authentication;
                var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                authenManager.SignIn(new AuthenticationProperties(), userIdentity);

                // Kiểm tra vai trò người dùng
                var roles = userManager.GetRoles(user.Id);

                if (roles.Contains("Admin"))
                {
                    // Nếu người dùng là Admin, chuyển hướng đến trang Admin
                    return RedirectToAction("Index", "Admin", new { area = "Admin" }); // Chuyển hướng tới controller Admin
                }
                else
                {
                    // Nếu không phải Admin, chuyển hướng tới trang chủ
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            { 
                ModelState.AddModelError("myError", "Invalid UserName and Password.");  
                return View(); 
            }
        }
        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}