using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class DetalleVenta
    {
        [Key]
        public int IdDetalleVenta { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [ForeignKey(nameof(IdVenta))]
        public Venta? Venta { get; set; }

        [Required]
        public int IdItemNegocio { get; set; }

        [ForeignKey(nameof(IdItemNegocio))]
        public ItemNegocio? ItemNegocio { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "numeric(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Column(TypeName = "numeric(10,2)")]
        public decimal Subtotal { get; set; }
    }
}
