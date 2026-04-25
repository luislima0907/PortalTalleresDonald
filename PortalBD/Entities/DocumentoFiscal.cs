using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

[PrimaryKey("Serie", "Numero", "CodigoTipoDocumentoFiscal")]
[Index("FechaEmision", "Estado", Name = "IX_DocumentoFiscal_FechaEmision")]
public partial class DocumentoFiscal
{
    [Key]
    public int CodigoTipoDocumentoFiscal { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string Serie { get; set; } = null!;

    [Key]
    public int Numero { get; set; }

    public DateOnly FechaEmision { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? NIT { get; set; }

    [Column(TypeName = "money")]
    public decimal ValorTotal { get; set; }

    [Column(TypeName = "money")]
    public decimal? IVA { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    [ForeignKey("CodigoTipoDocumentoFiscal")]
    [InverseProperty("DocumentoFiscal")]
    public virtual TipoDocumentoFiscal CodigoTipoDocumentoFiscalNavigation { get; set; } = null!;

    [InverseProperty("DocumentoFiscal")]
    public virtual ICollection<DetalleManoDeObra> DetalleManoDeObra { get; set; } = new List<DetalleManoDeObra>();

    [InverseProperty("DocumentoFiscal")]
    public virtual ICollection<DetallePago> DetallePago { get; set; } = new List<DetallePago>();

    [InverseProperty("DocumentoFiscal")]
    public virtual ICollection<Ventas> Ventas { get; set; } = new List<Ventas>();
}
