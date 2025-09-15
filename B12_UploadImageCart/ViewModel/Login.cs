using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace B12_UploadImageCart.ViewModel
{
    public class Login
    {
        [Required(ErrorMessage = "Tên tài khoản không phù hợp!!!")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Mật khẩu không phù hợp!!!")]
        public string Password { get; set; }
    }
}