using System.ComponentModel.DataAnnotations;

namespace clase10.Models
{
    public class CursoModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Name { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Description { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string duracionHoras { get; set; }


        //relacion entre la tabla estudiante y curso

        public int EstudianteModelId { get; set; }
        public EstudianteModel EstudianteModel { get; set;}
    }
}
