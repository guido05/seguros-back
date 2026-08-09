using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Estado_siniestro
{
    public class EstadoSiniestroEntity
    {
        [Key]
        public int Id { get; set; }
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}