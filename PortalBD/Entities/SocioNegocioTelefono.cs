using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CodigoSocio", "CodigoSocioNegocioTelefono")]
public partial class SocioNegocioTelefono
{
    [Key]
    public int CodigoSocio { get; set; }

    [Key]
    public int CodigoSocioNegocioTelefono { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? Numero { get; set; }

    public short? CodigoTipoTelefono { get; set; }

    [ForeignKey("CodigoSocio")]
    [InverseProperty("SocioNegocioTelefono")]
    public virtual SocioNegocio CodigoSocioNavigation { get; set; } = null!;

    [ForeignKey("CodigoTipoTelefono")]
    [InverseProperty("SocioNegocioTelefono")]
    public virtual TipoTelefono? CodigoTipoTelefonoNavigation { get; set; }
}
