using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class Promocion
    {
        [Key]
        public int IdPromocion { get; set; }

        [Required]
        public int IdNegocio { get; set; }

        [ForeignKey(nameof(IdNegocio))]
        public Negocio? Negocio { get; set; }

        public int? IdItemNegocio { get; set; }

        [ForeignKey(nameof(IdItemNegocio))]
        public ItemNegocio? ItemNegocio { get; set; }

        [Required]
        [MaxLength(120)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        /// <summary>Giro Especial, Descuento, Cashback, Horario Promocional</summary>
        [MaxLength(50)]
        public string TipoPromocion { get; set; } = "Giro Especial";

        [Column(TypeName = "numeric(10,2)")]
        public decimal ValorDescuento { get; set; } = 0;

        public TimeSpan? HoraInicio { get; set; }

        public TimeSpan? HoraFin { get; set; }

        public DateTime FechaInicio { get; set; } = DateTime.Now;

        public DateTime? FechaFin { get; set; }

        public bool Activa { get; set; } = true;

        public ICollection<GiroRuleta> GirosRuleta { get; set; } = new List<GiroRuleta>();

        public ICollection<Recompensa> Recompensas { get; set; } = new List<Recompensa>();
    }
}
