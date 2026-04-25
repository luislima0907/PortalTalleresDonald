using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortalBD;

public partial class TipoDocumentoFiscal
{
    [Key]
    public int CodigoTipoDocumentoFiscal { get; set; }

    [StringLength(64)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [InverseProperty("CodigoTipoDocumentoFiscalNavigation")]
    public virtual ICollection<DocumentoFiscal> DocumentoFiscal { get; set; } = new List<DocumentoFiscal>();
}
