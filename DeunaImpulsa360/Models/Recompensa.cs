using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class Recompensa
    {
        [Key]
        public int IdRecompensa { get; set; }

        [Required]
        public int IdGiroRuleta { get; set; }

        [ForeignKey(nameof(IdGiroRuleta))]
        public GiroRuleta? GiroRuleta { get; set; }

        public int? IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Usuario? Cliente { get; set; }

        public int? IdPromocion { get; set; }

        [ForeignKey(nameof(IdPromocion))]
        public Promocion? Promocion { get; set; }

        /// <summary>$0.10 cashback, 5% descuento, Giro premium, Premio sorpresa</summary>
        [Required]
        [MaxLength(100)]
        public string Premio { get; set; } = string.Empty;

        /// <summary>Cashback, Descuento, Giro Premium, Premio Sorpresa</summary>
        [MaxLength(50)]
        public string TipoRecompensa { get; set; } = "Cashback";

        [Column(TypeName = "numeric(10,2)")]
        public decimal Valor { get; set; }

        /// <summary>Pendiente, Acreditado, Usado</summary>
        [MaxLength(30)]
        public string Estado { get; set; } = "Pendiente";

        public DateTime FechaGanada { get; set; } = DateTime.Now;

        public DateTime? FechaAcreditacion { get; set; }
    }
}
