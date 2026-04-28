using System.ComponentModel.DataAnnotations;

namespace JewelryWorkshop_APS.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "ФИО обязательно")]
        [MaxLength(60, ErrorMessage = "ФИО не может быть длиннее 60 символов")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон обязателен")]
        [RegularExpression(@"^(\+7|7|8)?[\s\-]?\(?[0-9]{3}\)?[\s\-]?[0-9]{3}[\s\-]?[0-9]{2}[\s\-]?[0-9]{2}$",
            ErrorMessage = "Введите корректный российский номер телефона (например: +7 999 123 45 67)")]
        [MaxLength(20)]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Электронная почта обязательна")]
        [EmailAddress(ErrorMessage = "Неверный формат электронной почты")]
        [MaxLength(60, ErrorMessage = "Электронная почта не может быть длиннее 60 символов")]
        [Display(Name = "Электронная почта")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(4, ErrorMessage = "Пароль должен быть не менее 4 символов")]
        [MaxLength(30, ErrorMessage = "Пароль не может быть длиннее 30 символов")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Подтверждение пароля обязательно")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        [Display(Name = "Подтверждение пароля")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}