using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class Negocio
    {
        [Key]
        public int IdNegocio { get; set; }

        public int? IdUsuarioPropietario { get; set; }

        [ForeignKey(nameof(IdUsuarioPropietario))]
        public Usuario? UsuarioPropietario { get; set; }

        public int? IdCategoriaNegocio { get; set; }

        [ForeignKey(nameof(IdCategoriaNegocio))]
        public CategoriaNegocio? CategoriaNegocio { get; set; }

        [Required]
        [MaxLength(120)]
        public string NombreNegocio { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Propietario { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        /// <summary>Productos, Servicios, Mixto</summary>
        [MaxLength(50)]
        public string TipoOperacion { get; set; } = "Productos";

        public bool ManejaInventario { get; set; } = true;

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<ItemNegocio> ItemsNegocio { get; set; } = new List<ItemNegocio>();

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

        public ICollection<Promocion> Promociones { get; set; } = new List<Promocion>();

        public ICollection<AlertaNegocio> AlertasNegocio { get; set; } = new List<AlertaNegocio>();
    }
}
