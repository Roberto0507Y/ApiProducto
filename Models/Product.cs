using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaApi.Models
{
    [Table("Productos")]
    public class Product
    {
        [Key]
        [Column("id_producto")]
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("codigo", TypeName = "varchar(10)")]
        public string Codigo { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("producto", TypeName = "varchar(50)")]
        public string Nombre { get; set; }

        [MaxLength(300)]
        [Column("descripcion", TypeName = "varchar(300)")]
        public string? Descripcion { get; set; }

        [MaxLength(50)]
        [Column("presentacion", TypeName = "varchar(50)")]
        public string? Presentacion { get; set; }

        [Column("precio_costo", TypeName = "decimal(8,2)")]
        public decimal? PrecioCosto { get; set; }

        [Column("fecha_vencimiento", TypeName = "date")]
        public DateTime? FechaVencimiento { get; set; }
    }
}
