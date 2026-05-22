using System.ComponentModel.DataAnnotations;

namespace DeunaImpulsa360.Models
{
    public class CategoriaNegocio
    {
        [Key]
        public int IdCategoriaNegocio { get; set; }

        /// <summary>Tienda, Restaurante, Cafetería, Barbería, Papelería, Ferretería, Consultorio, Otro</summary>
        [Required]
        [MaxLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Descripcion { get; set; }

        public bool Activa { get; set; } = true;

        public ICollection<Negocio> Negocios { get; set; } = new List<Negocio>();
    }
}
