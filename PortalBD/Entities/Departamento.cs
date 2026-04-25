using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class Departamento
{
    [Key]
    public short CodigoDepartamento { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string Descripcion { get; set; } = null!;

    [InverseProperty("DepartamentoCodigoNavigation")]
    public virtual ICollection<Municipio> Municipio { get; set; } = new List<Municipio>();
}
