using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("NumeroManoDeObra", "NumeroOrden")]
[Index("NumeroManoDeObra", "NumeroOrden", Name = "IX_DetalleManoObra_Join")]
[Index("CodigoManoObra", Name = "IX_Relationship24")]
[Index("CodigoEmpleado", Name = "IX_Relationship26")]
[Index("Serie", "Numero", "CodigoTipoDocumentoFiscal", Name = "IX_Relationship30")]
public partial class DetalleManoDeObra
{
    [Key]
    public int NumeroOrden { get; set; }

    [Key]
    public int NumeroManoDeObra { get; set; }

    public int Unidades { get; set; }

    public int? CodigoManoObra { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaInicio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaFin { get; set; }

    public int? CodigoEmpleado { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Serie { get; set; }

    public int? Numero { get; set; }

    public int? CodigoTipoDocumentoFiscal { get; set; }

    [ForeignKey("CodigoEmpleado")]
    [InverseProperty("DetalleManoDeObra")]
    public virtual Empleado? CodigoEmpleadoNavigation { get; set; }

    [ForeignKey("CodigoManoObra")]
    [InverseProperty("DetalleManoDeObra")]
    public virtual ManoObra? CodigoManoObraNavigation { get; set; }

    [InverseProperty("DetalleManoDeObra")]
    public virtual ICollection<DetalleMaterial> DetalleMaterial { get; set; } = new List<DetalleMaterial>();

    [ForeignKey("Serie, Numero, CodigoTipoDocumentoFiscal")]
    [InverseProperty("DetalleManoDeObra")]
    public virtual DocumentoFiscal? DocumentoFiscal { get; set; }

    [ForeignKey("NumeroOrden")]
    [InverseProperty("DetalleManoDeObra")]
    public virtual OrdeDeTrabajo NumeroOrdenNavigation { get; set; } = null!;
}
