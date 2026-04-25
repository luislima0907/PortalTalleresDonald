using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PortalBD;

namespace PortalBD.Context;

public partial class DonaldV2DbContext : DbContext
{
    public DonaldV2DbContext()
    {
    }

    public DonaldV2DbContext(DbContextOptions<DonaldV2DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistencia> Asistencia { get; set; }

    public virtual DbSet<Automovil> Automovil { get; set; }

    public virtual DbSet<Bodega> Bodega { get; set; }

    public virtual DbSet<Cita> Cita { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<ContratroTrabajo> ContratroTrabajo { get; set; }

    public virtual DbSet<Cotizacion> Cotizacion { get; set; }

    public virtual DbSet<Departamento> Departamento { get; set; }

    public virtual DbSet<DepartamentoTrabajo> DepartamentoTrabajo { get; set; }

    public virtual DbSet<DetalleCotizacion> DetalleCotizacion { get; set; }

    public virtual DbSet<DetalleManoDeObra> DetalleManoDeObra { get; set; }

    public virtual DbSet<DetalleMaterial> DetalleMaterial { get; set; }

    public virtual DbSet<DetalleMovimientoMaterial> DetalleMovimientoMaterial { get; set; }

    public virtual DbSet<DetalleNomina> DetalleNomina { get; set; }

    public virtual DbSet<DetallePago> DetallePago { get; set; }

    public virtual DbSet<DetallePedido> DetallePedido { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVenta { get; set; }

    public virtual DbSet<Diagnostico> Diagnostico { get; set; }

    public virtual DbSet<DocumentoFiscal> DocumentoFiscal { get; set; }

    public virtual DbSet<EjemploTransaccion> EjemploTransaccion { get; set; }

    public virtual DbSet<Empleado> Empleado { get; set; }

    public virtual DbSet<Linea> Linea { get; set; }

    public virtual DbSet<ManoObra> ManoObra { get; set; }

    public virtual DbSet<Marca> Marca { get; set; }

    public virtual DbSet<Material> Material { get; set; }

    public virtual DbSet<MovimientoMaterial> MovimientoMaterial { get; set; }

    public virtual DbSet<Municipio> Municipio { get; set; }

    public virtual DbSet<Nomina> Nomina { get; set; }

    public virtual DbSet<NominaResumen> NominaResumen { get; set; }

    public virtual DbSet<OrdeDeTrabajo> OrdeDeTrabajo { get; set; }

    public virtual DbSet<Pedido> Pedido { get; set; }

    public virtual DbSet<Proveedor> Proveedor { get; set; }

    public virtual DbSet<PuestoTrabajo> PuestoTrabajo { get; set; }

    public virtual DbSet<Requisicion> Requisicion { get; set; }

    public virtual DbSet<SocioNegocio> SocioNegocio { get; set; }

    public virtual DbSet<SocioNegocioDireccion> SocioNegocioDireccion { get; set; }

    public virtual DbSet<SocioNegocioTelefono> SocioNegocioTelefono { get; set; }

    public virtual DbSet<Sucursal> Sucursal { get; set; }

    public virtual DbSet<SucursalDireccion> SucursalDireccion { get; set; }

    public virtual DbSet<SucursalTelefono> SucursalTelefono { get; set; }

    public virtual DbSet<Taller> Taller { get; set; }

    public virtual DbSet<TipoAsistencia> TipoAsistencia { get; set; }

    public virtual DbSet<TipoDiagnostico> TipoDiagnostico { get; set; }

    public virtual DbSet<TipoDireccion> TipoDireccion { get; set; }

    public virtual DbSet<TipoDocumentoFiscal> TipoDocumentoFiscal { get; set; }

    public virtual DbSet<TipoMovimiento> TipoMovimiento { get; set; }

    public virtual DbSet<TipoMovimientoNomina> TipoMovimientoNomina { get; set; }

    public virtual DbSet<TipoPago> TipoPago { get; set; }

    public virtual DbSet<TipoSocioNegocio> TipoSocioNegocio { get; set; }

    public virtual DbSet<TipoTelefono> TipoTelefono { get; set; }

    public virtual DbSet<Ventas> Ventas { get; set; }

    public virtual DbSet<vAutomovil> vAutomovil { get; set; }

    public virtual DbSet<vClientess> vClientess { get; set; }

    public virtual DbSet<vEmpleados> vEmpleados { get; set; }

    public virtual DbSet<vProveedor> vProveedor { get; set; }

    public virtual DbSet<vProveedores> vProveedores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.101.100;Database=DonaldV2;User Id=luis;Password=Hola123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.Asistencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship49");

            entity.HasOne(d => d.CodigoTipoAsistenciaNavigation).WithMany(p => p.Asistencia).HasConstraintName("Relationship50");
        });

        modelBuilder.Entity<Automovil>(entity =>
        {
            entity.Property(e => e.CodigoAutomovil).ValueGeneratedNever();

            entity.HasOne(d => d.Linea).WithMany(p => p.Automovil).HasConstraintName("Relationship5");
        });

        modelBuilder.Entity<Bodega>(entity =>
        {
            entity.HasOne(d => d.CodigoSucursalNavigation).WithMany(p => p.Bodega)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship43");
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.Property(e => e.NumeroCita).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoAutomovilNavigation).WithMany(p => p.Cita).HasConstraintName("Relationship20");

            entity.HasOne(d => d.CodigoClienteNavigation).WithMany(p => p.Cita).HasConstraintName("Relationship18");

            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.Cita).HasConstraintName("Relationship19");

            entity.HasOne(d => d.CodigoSucursalNavigation).WithMany(p => p.Cita).HasConstraintName("Relationship17");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(e => e.CodigoCliente).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoSocioNavigation).WithMany(p => p.Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship3");
        });

        modelBuilder.Entity<ContratroTrabajo>(entity =>
        {
            entity.Property(e => e.Estado).IsFixedLength();

            entity.HasOne(d => d.CodigoDepartamentoTrabajoNavigation).WithMany(p => p.ContratroTrabajo).HasConstraintName("Relationship58");

            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.ContratroTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship57");

            entity.HasOne(d => d.CodigoPuestoTrabajoNavigation).WithMany(p => p.ContratroTrabajo).HasConstraintName("Relationship59");

            entity.HasOne(d => d.CodigoTallerNavigation).WithMany(p => p.ContratroTrabajo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship56");
        });

        modelBuilder.Entity<Cotizacion>(entity =>
        {
            entity.HasOne(d => d.CodigoProveedoreNavigation).WithMany(p => p.Cotizacion).HasConstraintName("Relationship38");

            entity.HasOne(d => d.NumeroRequisionNavigation).WithMany(p => p.Cotizacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship35");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.Property(e => e.CodigoDepartamento).ValueGeneratedNever();
        });

        modelBuilder.Entity<DepartamentoTrabajo>(entity =>
        {
            entity.Property(e => e.CodigoDepartamentoTrabajo).ValueGeneratedNever();
        });

        modelBuilder.Entity<DetalleCotizacion>(entity =>
        {
            entity.HasOne(d => d.CodigoMaterialNavigation).WithMany(p => p.DetalleCotizacion).HasConstraintName("Relationship37");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.DetalleCotizacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship36");
        });

        modelBuilder.Entity<DetalleManoDeObra>(entity =>
        {
            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.DetalleManoDeObra).HasConstraintName("Relationship26");

            entity.HasOne(d => d.CodigoManoObraNavigation).WithMany(p => p.DetalleManoDeObra).HasConstraintName("Relationship24");

            entity.HasOne(d => d.NumeroOrdenNavigation).WithMany(p => p.DetalleManoDeObra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship25");

            entity.HasOne(d => d.DocumentoFiscal).WithMany(p => p.DetalleManoDeObra).HasConstraintName("Relationship30");
        });

        modelBuilder.Entity<DetalleMaterial>(entity =>
        {
            entity.HasOne(d => d.CodigoMaterialNavigation).WithMany(p => p.DetalleMaterial).HasConstraintName("Relationship27");

            entity.HasOne(d => d.DetalleManoDeObra).WithMany(p => p.DetalleMaterial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship28");
        });

        modelBuilder.Entity<DetalleMovimientoMaterial>(entity =>
        {
            entity.Property(e => e.NumeroMovimiento).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoMaterialNavigation).WithMany(p => p.DetalleMovimientoMaterial).HasConstraintName("Relationship47");

            entity.HasOne(d => d.NumeroMovimientoNavigation).WithOne(p => p.DetalleMovimientoMaterial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship46");
        });

        modelBuilder.Entity<DetalleNomina>(entity =>
        {
            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.DetalleNomina).HasConstraintName("Relationship54");

            entity.HasOne(d => d.CodigoTipoMovimientoNominaNavigation).WithMany(p => p.DetalleNomina).HasConstraintName("Relationship52");

            entity.HasOne(d => d.Nomina).WithMany(p => p.DetalleNomina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship51");
        });

        modelBuilder.Entity<DetallePago>(entity =>
        {
            entity.HasOne(d => d.CodigoTipoPagoNavigation).WithMany(p => p.DetallePago).HasConstraintName("Relationship32");

            entity.HasOne(d => d.DocumentoFiscal).WithMany(p => p.DetallePago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship31");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasOne(d => d.CodigoMaterialNavigation).WithMany(p => p.DetallePedido).HasConstraintName("Relationship42");

            entity.HasOne(d => d.NumeroPedidoNavigation).WithMany(p => p.DetallePedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship41");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.DetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Ventas");

            entity.HasOne(d => d.DetalleMaterial).WithMany(p => p.DetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_DetalleMaterial");
        });

        modelBuilder.Entity<Diagnostico>(entity =>
        {
            entity.Property(e => e.NumeroDiagnostico).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoDiagnosticoNavigation).WithMany(p => p.Diagnostico).HasConstraintName("Relationship22");

            entity.HasOne(d => d.NumeroCitaNavigation).WithMany(p => p.Diagnostico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship21");
        });

        modelBuilder.Entity<DocumentoFiscal>(entity =>
        {
            entity.HasOne(d => d.CodigoTipoDocumentoFiscalNavigation).WithMany(p => p.DocumentoFiscal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship29");
        });

        modelBuilder.Entity<EjemploTransaccion>(entity =>
        {
            entity.Property(e => e.FechaTransaccion).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.Property(e => e.CodigoEmpleado).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoSocioNavigation).WithMany(p => p.Empleado).HasConstraintName("Relationship6");
        });

        modelBuilder.Entity<Linea>(entity =>
        {
            entity.HasOne(d => d.CodigoMarcaNavigation).WithMany(p => p.Linea)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship4");
        });

        modelBuilder.Entity<ManoObra>(entity =>
        {
            entity.Property(e => e.CodigoManoObra).ValueGeneratedNever();
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.Property(e => e.CodigoMarca).ValueGeneratedNever();
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.Property(e => e.CodigoMaterial).ValueGeneratedNever();
        });

        modelBuilder.Entity<MovimientoMaterial>(entity =>
        {
            entity.Property(e => e.NumeroMovimiento).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoTipoMovimientoNavigation).WithMany(p => p.MovimientoMaterial).HasConstraintName("Relationship45");

            entity.HasOne(d => d.Bodega).WithMany(p => p.MovimientoMaterial).HasConstraintName("Relationship44");
        });

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.HasOne(d => d.DepartamentoCodigoNavigation).WithMany(p => p.Municipio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship7");
        });

        modelBuilder.Entity<Nomina>(entity =>
        {
            entity.HasOne(d => d.CodigoSucursalNavigation).WithMany(p => p.Nomina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship60");
        });

        modelBuilder.Entity<NominaResumen>(entity =>
        {
            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.NominaResumen).HasConstraintName("Relationship55");

            entity.HasOne(d => d.Nomina).WithMany(p => p.NominaResumen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship53");
        });

        modelBuilder.Entity<OrdeDeTrabajo>(entity =>
        {
            entity.Property(e => e.NumeroOrden).ValueGeneratedNever();
            entity.Property(e => e.Estado).IsFixedLength();

            entity.HasOne(d => d.NumeroCitaNavigation).WithMany(p => p.OrdeDeTrabajo).HasConstraintName("Relationship23");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.Property(e => e.NumeroPedido).ValueGeneratedNever();

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.Pedido).HasConstraintName("Relationship40");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.Property(e => e.CodigoProveedor).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoSocioNavigation).WithMany(p => p.Proveedor).HasConstraintName("Relationship33");
        });

        modelBuilder.Entity<PuestoTrabajo>(entity =>
        {
            entity.Property(e => e.CodigoPuestoTrabajo).ValueGeneratedNever();
        });

        modelBuilder.Entity<Requisicion>(entity =>
        {
            entity.Property(e => e.NumeroRequision).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoEmpleadoNavigation).WithMany(p => p.Requisicion).HasConstraintName("Relationship48");

            entity.HasOne(d => d.CodigoSucursalNavigation).WithMany(p => p.Requisicion).HasConstraintName("Relationship34");
        });

        modelBuilder.Entity<SocioNegocio>(entity =>
        {
            entity.Property(e => e.CodigoSocio).ValueGeneratedNever();
            entity.Property(e => e.Genero).IsFixedLength();

            entity.HasOne(d => d.CodigoTipoSocioNegocioNavigation).WithMany(p => p.SocioNegocio).HasConstraintName("Relationship2");
        });

        modelBuilder.Entity<SocioNegocioDireccion>(entity =>
        {
            entity.Property(e => e.CodigoSocioNegocioDireccion).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoTipoDireccionNavigation).WithMany(p => p.SocioNegocioDireccion).HasConstraintName("Relationship15");

            entity.HasOne(d => d.Municipio).WithMany(p => p.SocioNegocioDireccion).HasConstraintName("Relationship16");
        });

        modelBuilder.Entity<SocioNegocioTelefono>(entity =>
        {
            entity.HasOne(d => d.CodigoSocioNavigation).WithMany(p => p.SocioNegocioTelefono)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocioNegocioTelefono_SocioNegocio");

            entity.HasOne(d => d.CodigoTipoTelefonoNavigation).WithMany(p => p.SocioNegocioTelefono).HasConstraintName("FK_SocioNegocioTelefono_TipoTelefono");
        });

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.Property(e => e.CodigoSucursal).ValueGeneratedNever();

            entity.HasOne(d => d.CodigoTallerNavigation).WithMany(p => p.Sucursal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TallerPosee");
        });

        modelBuilder.Entity<SucursalDireccion>(entity =>
        {
            entity.HasOne(d => d.CodigoSucursalNavigation).WithMany(p => p.SucursalDireccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Relationship9");

            entity.HasOne(d => d.CodigoTipoDireccionNavigation).WithMany(p => p.SucursalDireccion).HasConstraintName("Relationship10");

            entity.HasOne(d => d.Municipio).WithMany(p => p.SucursalDireccion).HasConstraintName("Relationship8");
        });

        modelBuilder.Entity<Taller>(entity =>
        {
            entity.Property(e => e.CodigoTaller).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoAsistencia>(entity =>
        {
            entity.Property(e => e.CodigoTipoAsistencia).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoDiagnostico>(entity =>
        {
            entity.Property(e => e.CodigoDiagnostico).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoDireccion>(entity =>
        {
            entity.Property(e => e.CodigoTipoDireccion).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoDocumentoFiscal>(entity =>
        {
            entity.Property(e => e.CodigoTipoDocumentoFiscal).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoMovimiento>(entity =>
        {
            entity.Property(e => e.CodigoTipoMovimiento).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoMovimientoNomina>(entity =>
        {
            entity.Property(e => e.CodigoTipoMovimientoNomina).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoPago>(entity =>
        {
            entity.Property(e => e.CodigoTipoPago).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoSocioNegocio>(entity =>
        {
            entity.Property(e => e.CodigoTipoSocioNegocio).ValueGeneratedNever();
        });

        modelBuilder.Entity<TipoTelefono>(entity =>
        {
            entity.Property(e => e.CodigoTipoTelefono).ValueGeneratedNever();
        });

        modelBuilder.Entity<Ventas>(entity =>
        {
            entity.HasKey(e => e.IdVenta).HasName("PK__Ventas__BC1240BD2B923261");

            entity.Property(e => e.IdVenta).ValueGeneratedNever();
            entity.Property(e => e.Estado).HasDefaultValue("A");

            entity.HasOne(d => d.CodigoClienteNavigation).WithMany(p => p.Ventas).HasConstraintName("FK_Ventas_Cliente");

            entity.HasOne(d => d.CodigoSucursalNavigation).WithMany(p => p.Ventas).HasConstraintName("FK_Ventas_Sucursal");

            entity.HasOne(d => d.CodigoTallerNavigation).WithMany(p => p.Ventas).HasConstraintName("FK_Ventas_Taller");

            entity.HasOne(d => d.DocumentoFiscal).WithMany(p => p.Ventas).HasConstraintName("FK_Ventas_DocumentoFiscal");
        });

        modelBuilder.Entity<vAutomovil>(entity =>
        {
            entity.ToView("vAutomovil");
        });

        modelBuilder.Entity<vClientess>(entity =>
        {
            entity.ToView("vClientess");
        });

        modelBuilder.Entity<vEmpleados>(entity =>
        {
            entity.ToView("vEmpleados");
        });

        modelBuilder.Entity<vProveedor>(entity =>
        {
            entity.ToView("vProveedor");
        });

        modelBuilder.Entity<vProveedores>(entity =>
        {
            entity.ToView("vProveedores");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
