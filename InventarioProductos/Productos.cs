using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioProductos
{
    public class Productos
    {
        [Key]
        public int id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Producto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public int Stop { get; set; }
    }
}