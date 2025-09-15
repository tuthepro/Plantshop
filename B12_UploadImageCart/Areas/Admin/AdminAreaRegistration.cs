using System.Web.Mvc;

namespace B12_UploadImageCart.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Admin";  // Đặt tên khu vực là "Admin"
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            // Đăng ký route cho khu vực Admin và chỉ định namespace
            context.MapRoute(
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "B12_UploadImageCart.Areas.Admin.Controllers" }  // Chỉ định namespace của Admin
            );
        }
    }
}
