using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
namespace B12_UploadImageCart.ViewModel
{
    public class Register
    {
        public string Id { get; set; }
        [Required(ErrorMessage ="Tên tài khoản không phù hợp!!!")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Mật khẩu không phù hợp!!!")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Mật khẩu không phù hợp!!!")]
        [Compare("Password",ErrorMessage ="Trường mật khẩu và xác nhận mật khẩu phải giống nhau!!!")]
        public string ConfirmPassword { get; set; }
        [EmailAddress(ErrorMessage ="Email không phù hợp!!!")]
        [Required(ErrorMessage = "Email không phù hợp!!! ")]
        public string Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; }
        public string City { get; set; }
        public DateTime? Birthday { get; set; }
    }
}