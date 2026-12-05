using System.ComponentModel.DataAnnotations;

namespace Core.Application.ViewModels.Login;

public class LoginViewModel
{
    [Required(ErrorMessage = "Debes ingresar el nombre de usuario")]
    [DataType(DataType.Text)]
    public required string UserName { get; set; }

    [Required(ErrorMessage = "Debes ingresar la contraseña")]
    [DataType(DataType.Password)]
    public required string Password { get; set; }
}