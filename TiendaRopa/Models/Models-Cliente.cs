using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TiendaRopa.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}