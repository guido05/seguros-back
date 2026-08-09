using Domain.Entities.Marca;
using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Modelo
{
    public class ModeloEntity
    {
        [Key]
        public int Id { get; set; }
        public int MarcaId { get; set; }
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        public MarcaEntity? Marca { get; set; } // navegación, para el Include del ListDto
    }
}
