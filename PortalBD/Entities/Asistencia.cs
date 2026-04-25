using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("CorellativoAsistencia", "CodigoEmpleado")]
[Index("CodigoTipoAsistencia", Name = "IX_Relationship50")]
public partial class Asistencia
{
    [Key]
    public int CorellativoAsistencia { get; set; }

    [Key]
    public int CodigoEmpleado { get; set; }

    public short? CodigoTipoAsistencia { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaIngreso { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaEgreso { get; set; }

    [StringLength(128)]
    [Unicode(false)]
    public string? Origen { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("Asistencia")]
    public virtual Empleado CodigoEmpleadoNavigation { get; set; } = null!;

    [ForeignKey("CodigoTipoAsistencia")]
    [InverseProperty("Asistencia")]
    public virtual TipoAsistencia? CodigoTipoAsistenciaNavigation { get; set; }
}
