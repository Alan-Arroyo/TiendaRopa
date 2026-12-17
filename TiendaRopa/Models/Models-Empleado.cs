using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TiendaRopa.Models
{
    public class Empleado
    {
        [Key]
        public int EmpleadoId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}