using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class AlertaNegocio
    {
        [Key]
        public int IdAlertaNegocio { get; set; }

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
        public string? Mensaje { get; set; }

        /// <summary>Inventario, BajaVenta, HorarioBajo, Recomendacion</summary>
        [MaxLength(50)]
        public string TipoAlerta { get; set; } = "Inventario";

        /// <summary>Informativo, Bajo, Medio, Critico</summary>
        [MaxLength(30)]
        public string Nivel { get; set; } = "Bajo";

        public bool Leida { get; set; } = false;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
