using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class ItemNegocio
    {
        [Key]
        public int IdItemNegocio { get; set; }

        [Required]
        public int IdNegocio { get; set; }

        [ForeignKey(nameof(IdNegocio))]
        public Negocio? Negocio { get; set; }

        /// <summary>Empanada, Corte de cabello, Consulta, Combo desayuno, Cuaderno</summary>
        [Required]
        [MaxLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        /// <summary>Producto, Servicio, Combo, Paquete</summary>
        [Required]
        [MaxLength(30)]
        public string TipoItem { get; set; } = "Producto";

        [Required]
        [Column(TypeName = "numeric(10,2)")]
        public decimal Precio { get; set; }

        public bool ManejaStock { get; set; } = true;

        public int? Stock { get; set; }

        public int? StockMinimo { get; set; }

        /// <summary>Disponible, Bajo, Critico, Agotado, NoDisponible</summary>
        [MaxLength(30)]
        public string Estado { get; set; } = "Disponible";

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();

        public ICollection<Promocion> Promociones { get; set; } = new List<Promocion>();

        public ICollection<AlertaNegocio> AlertasNegocio { get; set; } = new List<AlertaNegocio>();
    }
}
