using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        [Required]
        public int IdNegocio { get; set; }

        [ForeignKey(nameof(IdNegocio))]
        public Negocio? Negocio { get; set; }

        public int? IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Usuario? Cliente { get; set; }

        [Required]
        [Column(TypeName = "numeric(10,2)")]
        public decimal Total { get; set; }

        [MaxLength(30)]
        public string MetodoPago { get; set; } = "Deuna QR";

        /// <summary>Confirmado, Pendiente, Fallido</summary>
        [MaxLength(30)]
        public string EstadoPago { get; set; } = "Confirmado";

        public DateTime FechaVenta { get; set; } = DateTime.Now;

        public bool GeneroGiro { get; set; } = false;

        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();

        public GiroRuleta? GiroRuleta { get; set; }
    }
}
