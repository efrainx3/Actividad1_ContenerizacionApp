using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Actividad1.Models;

[Table("Proveedor")]
public partial class Proveedor
{
    [Key]
    public Guid IdProveedor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    [Display(Name = "Nombre proveedor")]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Contacto { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = null!;

    [Column(TypeName = "datetime")]
    [Display(Name = "Fecha de registro")]
    public DateTime FechaRegistro { get; set; }

    [Display(Name = "Código de municipio")]
    public int? CodigoMunicipio { get; set; }

    public bool? Activo { get; set; }

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
