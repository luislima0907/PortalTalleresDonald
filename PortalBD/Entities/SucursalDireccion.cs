using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoSucursalDireccion", "CodigoSucursal")]
[Index("CodigoTipoDireccion", Name = "IX_Relationship10")]
[Index("CodigoMunicipio", "DepartamentoCodigo", Name = "IX_Relationship8")]
public partial class SucursalDireccion
{
    [Key]
    public int CodigoSucursal { get; set; }

    [Key]
    public int CodigoSucursalDireccion { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Calle { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Avenida { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? Otro { get; set; }

    public short? Zona { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Colonia { get; set; }

    public short? CodigoMunicipio { get; set; }

    public short? DepartamentoCodigo { get; set; }

    public short? CodigoTipoDireccion { get; set; }

    [ForeignKey("CodigoSucursal")]
    [InverseProperty("SucursalDireccion")]
    public virtual Sucursal CodigoSucursalNavigation { get; set; } = null!;

    [ForeignKey("CodigoTipoDireccion")]
    [InverseProperty("SucursalDireccion")]
    public virtual TipoDireccion? CodigoTipoDireccionNavigation { get; set; }

    [ForeignKey("CodigoMunicipio, DepartamentoCodigo")]
    [InverseProperty("SucursalDireccion")]
    public virtual Municipio? Municipio { get; set; }
}
