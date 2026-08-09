using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Referencia_externa
{
    public class ReferenciaExterna
    {
        [Key]
        public int Id { get; set; }
        public string Origen { get; set; } = string.Empty;      // "ArgAutosApi", futuro: "Dnrpa"
        public string TipoEntidad { get; set; } = string.Empty; // "Marca", "Modelo"
        public int EntidadId { get; set; }                      // el Id local (de Marca o Modelo)
        public string ExternalId { get; set; } = string.Empty;  // el Id que usa la API externa
    }
}
