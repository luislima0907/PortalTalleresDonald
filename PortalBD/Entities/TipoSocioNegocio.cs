using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoSocioNegocio
{
    [Key]
    public int CodigoTipoSocioNegocio { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    public bool? EsPersona { get; set; }

    [InverseProperty("CodigoTipoSocioNegocioNavigation")]
    public virtual ICollection<SocioNegocio> SocioNegocio { get; set; } = new List<SocioNegocio>();
}
