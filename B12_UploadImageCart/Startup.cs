using Microsoft.Owin;
using Owin;
using System;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security.Cookies;
using Microsoft.AspNet.Identity.EntityFramework;
using B12_UploadImageCart.Identity;

[assembly: OwinStartup(typeof(B12_UploadImageCart.Startup))]

namespace B12_UploadImageCart
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=316888
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login")
            });
            this.CreateRoleAndUsers();
        }

        public void CreateRoleAndUsers()
        {
            var roleManeger = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(new AppDbContext()));
            var appDbContext = new AppDbContext();
            var appUserStore = new AppUserStore(appDbContext);
            var userManeger = new AppUserManager(appUserStore);

            if (!roleManeger.RoleExists("Admin"))
            {
                var role = new IdentityRole();
                role.Name = "Admin";
                roleManeger.Create(role);
            }

            if (userManeger.FindByName("admin") == null)
            {
                var user = new AppUser();
                user.UserName = "admin";
                user.Email = "admin@gmail.com";
                string userpassword = "admin123";

                var checkUser = userManeger.Create(user, userpassword);
                if (checkUser.Succeeded)
                {
                    userManeger.AddToRole(user.Id, "Admin");
                }
            }

            if (!roleManeger.RoleExists("Customer"))
            {
                var role = new IdentityRole();
                role.Name = "Customer";
                roleManeger.Create(role);
            }
        }
    }
}

