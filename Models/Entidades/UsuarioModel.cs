using System.ComponentModel.DataAnnotations;
using Tipo_Datos_Semana2.Models.Entidades.Base;

namespace Tipo_Datos_Semana2.Models.Entidades
{
    public class UsuarioModel: BaseModel
    {
        [EmailAddress(ErrorMessage ="El formato no es de correo electronico")]
        [Required(ErrorMessage ="El campo es requerido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Password { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string ConfirmPassword { get; set; }
    }
}
