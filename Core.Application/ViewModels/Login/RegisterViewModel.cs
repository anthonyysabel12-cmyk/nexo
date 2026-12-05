using System.ComponentModel.DataAnnotations;

namespace Core.Application.ViewModels.Login
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Nombre es requerido.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Apellido es requerido.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email es requerido.")]
        [EmailAddress(ErrorMessage = "Introduzca una direccion de email valdia.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contraseña es requerida.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por favor confirme su contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numero de telefono es requerido")]
        [Phone(ErrorMessage = "Introduzca un numero de telefono valido.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por favor seleccione su tipo de cuenta.")]
        public string Role { get; set; } = string.Empty;
    }
}
