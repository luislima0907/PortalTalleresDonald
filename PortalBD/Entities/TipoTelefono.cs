using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoTelefono
{
    [Key]
    public short CodigoTipoTelefono { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    [InverseProperty("CodigoTipoTelefonoNavigation")]
    public virtual ICollection<SocioNegocioTelefono> SocioNegocioTelefono { get; set; } = new List<SocioNegocioTelefono>();
}
