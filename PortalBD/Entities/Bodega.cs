using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoBodega", "CodigoSucursal")]
public partial class Bodega
{
    [Key]
    public int CodigoSucursal { get; set; }

    [Key]
    public int CodigoBodega { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [ForeignKey("CodigoSucursal")]
    [InverseProperty("Bodega")]
    public virtual Sucursal CodigoSucursalNavigation { get; set; } = null!;

    [InverseProperty("Bodega")]
    public virtual ICollection<MovimientoMaterial> MovimientoMaterial { get; set; } = new List<MovimientoMaterial>();
}
