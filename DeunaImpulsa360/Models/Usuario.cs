using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeunaImpulsa360.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>Cliente, Negocio, Administrador</summary>
        [Required]
        [MaxLength(30)]
        public string Rol { get; set; } = "Cliente";

        [MaxLength(120)]
        public string? Correo { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Activo { get; set; } = true;

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

        public ICollection<GiroRuleta> GirosRuleta { get; set; } = new List<GiroRuleta>();

        public ICollection<Recompensa> Recompensas { get; set; } = new List<Recompensa>();
    }
}
