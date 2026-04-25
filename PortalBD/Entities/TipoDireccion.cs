using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoDireccion
{
    [Key]
    public short CodigoTipoDireccion { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    [InverseProperty("CodigoTipoDireccionNavigation")]
    public virtual ICollection<SocioNegocioDireccion> SocioNegocioDireccion { get; set; } = new List<SocioNegocioDireccion>();

    [InverseProperty("CodigoTipoDireccionNavigation")]
    public virtual ICollection<SucursalDireccion> SucursalDireccion { get; set; } = new List<SucursalDireccion>();
}
