using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Actividad1.Models;

[Table("Municipio")]
public partial class Municipio
{
    [Key]
    public int CodigoMunicipio { get; set; }

    public short CodigoDepartamento { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string NombreMunicipio { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? NombreDepartamento { get; set; }
}
