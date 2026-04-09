using System.ComponentModel.DataAnnotations;

namespace TiendaVirtualBrian.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }
    }
}
