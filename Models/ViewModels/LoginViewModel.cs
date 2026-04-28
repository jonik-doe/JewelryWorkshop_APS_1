using System.ComponentModel.DataAnnotations;

namespace JewelryWorkshop_APS.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Электронная почта обязательна")]
        [EmailAddress(ErrorMessage = "Неверный формат электронной почты")]
        [MaxLength(60, ErrorMessage = "Электронная почта не может быть длиннее 60 символов")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(4, ErrorMessage = "Пароль должен быть не менее 4 символов")]
        [MaxLength(30, ErrorMessage = "Пароль не может быть длиннее 30 символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Запомнить меня")]
        public bool RememberMe { get; set; }
    }
}