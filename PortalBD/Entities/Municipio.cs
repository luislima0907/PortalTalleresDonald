using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoMunicipio", "DepartamentoCodigo")]
public partial class Municipio
{
    [Key]
    public short DepartamentoCodigo { get; set; }

    [Key]
    public short CodigoMunicipio { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [ForeignKey("DepartamentoCodigo")]
    [InverseProperty("Municipio")]
    public virtual Departamento DepartamentoCodigoNavigation { get; set; } = null!;

    [InverseProperty("Municipio")]
    public virtual ICollection<SocioNegocioDireccion> SocioNegocioDireccion { get; set; } = new List<SocioNegocioDireccion>();

    [InverseProperty("Municipio")]
    public virtual ICollection<SucursalDireccion> SucursalDireccion { get; set; } = new List<SucursalDireccion>();
}
