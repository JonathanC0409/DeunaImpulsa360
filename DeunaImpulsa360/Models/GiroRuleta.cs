using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class GiroRuleta
    {
        [Key]
        public int IdGiroRuleta { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [ForeignKey(nameof(IdVenta))]
        public Venta? Venta { get; set; }

        public int? IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Usuario? Cliente { get; set; }

        public int? IdPromocion { get; set; }

        [ForeignKey(nameof(IdPromocion))]
        public Promocion? Promocion { get; set; }

        /// <summary>Basico, Mejorado, Especial, Premium</summary>
        [MaxLength(40)]
        public string TipoGiro { get; set; } = "Basico";

        [Column(TypeName = "numeric(10,2)")]
        public decimal MontoCompra { get; set; }

        /// <summary>1 compra desde $1, 2 compra desde $5, 3 quinta compra, 4 horario promocional</summary>
        public int Nivel { get; set; } = 1;

        public bool Usado { get; set; } = false;

        public DateTime FechaGenerado { get; set; } = DateTime.Now;

        public DateTime? FechaUsado { get; set; }

        public Recompensa? Recompensa { get; set; }
    }
}
