using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Actividad1.Models;

[Table("Producto")]
public partial class Producto
{
    [Key]
    public Guid IdProducto { get; set; }

    public Guid IdProveedor { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = null!;

    [Column(TypeName = "decimal(18, 0)")]
    [DisplayFormat(DataFormatString = "{0:C}")]
    public decimal Precio { get; set; }

    public int Cantidad { get; set; }

    [Column("CodigoSKU")]
    public int CodigoSku { get; set; }

    public bool Activo { get; set; }

    [Display(Name ="Fecha creación")]
    [Column(TypeName = "datetime")]
    public DateTime? FechaCreacion { get; set; }

    [ForeignKey("IdProveedor")]
    [InverseProperty("Productos")]
    public virtual Proveedor IdProveedorNavigation { get; set; } = null!;
}
