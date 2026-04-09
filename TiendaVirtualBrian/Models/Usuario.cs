using System.ComponentModel.DataAnnotations;

namespace TiendaVirtualBrian.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Celular { get; set; }

        public string Rol { get; set; }
    }
}