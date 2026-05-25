using System;
using System.ComponentModel.DataAnnotations;

namespace AutoWashProMVC.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ!")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên!")]
        public string Password { get; set; } = string.Empty;
    }
}
