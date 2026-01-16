namespace clase10.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics.CodeAnalysis;

    public class EstudianteModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public int Edad { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(10,ErrorMessage ="La cedula debe tener 10 digitos")]
        // [Key] comento por posible error al crear el controlador, segun gemini
        public string cedula { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        [DataType(DataType.EmailAddress,ErrorMessage ="No tiene el formato de correo electronico")]
        public string Email { get; set; }

    }
}
