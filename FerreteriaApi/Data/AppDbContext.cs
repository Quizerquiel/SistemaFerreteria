using System;
using System.Collections.Generic;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistencia> Asistencia { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<CierresCaja> CierresCajas { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Compra> Compras { get; set; }

    public virtual DbSet<Cotizacion> Cotizaciones { get; set; }

    public virtual DbSet<DetalleCompra> DetalleCompras { get; set; }

    public virtual DbSet<DetalleCotizacion> DetalleCotizaciones { get; set; }

    public virtual DbSet<DetalleDevolucionVenta> DetalleDevolucionVenta { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVenta { get; set; }

    public virtual DbSet<DevolucionVenta> DevolucionesVenta { get; set; }

    public virtual DbSet<Existencia> Existencias { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    public virtual DbSet<MovimientosInventario> MovimientosInventarios { get; set; }

    public virtual DbSet<PagoVenta> PagosVenta { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Proveedor> Proveedores { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sucursal> Sucursales { get; set; }

    public virtual DbSet<UnidadMedida> UnidadesMedida { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.AsistenciaId).HasName("PK__Asistenc__72710FA516E84AEE");

            entity.Property(e => e.FechaHora).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TipoRegistro)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Usuario).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Asistenci__Usuar__45BE5BA9");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.CategoriaId).HasName("PK__Categori__F353C1E5EB06D48C");

            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<CierresCaja>(entity =>
        {
            entity.HasKey(e => e.CierreCajaId).HasName("PK__CierresC__6A0CCAEEF2BDCF06");

            entity.ToTable("CierresCaja");

            entity.Property(e => e.Diferencia)
                .HasComputedColumnSql("([MontoFinalContado]-[MontoFinalSistema])", true)
                .HasColumnType("decimal(11, 2)");
            entity.Property(e => e.MontoFinalContado).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MontoFinalSistema).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MontoInicial).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(300);

            entity.HasOne(d => d.Sucursal).WithMany(p => p.CierresCajas)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CierresCa__Sucur__40F9A68C");

            entity.HasOne(d => d.Usuario).WithMany(p => p.CierresCajas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CierresCa__Usuar__41EDCAC5");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId).HasName("PK__Clientes__71ABD087EFE89322");

            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Documento).HasMaxLength(20);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.LimiteCredito).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.SaldoPendiente).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.TipoCliente)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Consumidor");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.CompraId).HasName("PK__Compras__067DA74566EC5962");

            entity.HasIndex(e => e.FechaCompra, "IX_Compras_Fecha");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Completada");
            entity.Property(e => e.FechaCompra).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.NumeroFactura).HasMaxLength(30);
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Compras)
                .HasForeignKey(d => d.ProveedorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compras__Proveed__787EE5A0");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Compras)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compras__Sucursa__797309D9");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Compras)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compras__Usuario__7A672E12");
        });

        modelBuilder.Entity<Cotizacion>(entity =>
        {
            entity.HasKey(e => e.CotizacionId).HasName("PK__Cotizaci__30443A79737E0347");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Vigente");
            entity.Property(e => e.FechaCotizacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.NombreContacto).HasMaxLength(150);
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Cotizacio__Clien__0D7A0286");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cotizacio__Sucur__0E6E26BF");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cotizacio__Usuar__0F624AF8");
        });

        modelBuilder.Entity<DetalleCompra>(entity =>
        {
            entity.HasKey(e => e.DetalleCompraId).HasName("PK__DetalleC__F7FC187A15831508");

            entity.ToTable("DetalleCompra", tb => tb.HasTrigger("trg_DetalleCompra_AfterInsert"));

            entity.HasIndex(e => e.CompraId, "IX_DetalleCompra_Compra");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal)
                .HasComputedColumnSql("([Cantidad]*[CostoUnitario])", true)
                .HasColumnType("decimal(21, 4)");

            entity.HasOne(d => d.Compra).WithMany(p => p.DetalleCompras)
                .HasForeignKey(d => d.CompraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleCo__Compr__01142BA1");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleCompras)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleCo__Produ__02084FDA");
        });

        modelBuilder.Entity<DetalleCotizacion>(entity =>
        {
            entity.HasKey(e => e.DetalleCotizacionId).HasName("PK__DetalleC__88EF692387F7EB67");

            entity.ToTable("DetalleCotizacion", tb => tb.HasTrigger("trg_DetalleCotizacion_AfterInsert"));

            entity.HasIndex(e => e.CotizacionId, "IX_DetalleCotizacion_Cotizacion");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal)
                .HasComputedColumnSql("([Cantidad]*[PrecioUnitario])", true)
                .HasColumnType("decimal(21, 4)");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.DetalleCotizaciones)
                .HasForeignKey(d => d.CotizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleCo__Cotiz__160F4887");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleCotizaciones)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleCo__Produ__17036CC0");
        });

        modelBuilder.Entity<DetalleDevolucionVenta>(entity =>
        {
            entity.HasKey(e => e.DetalleDevolucionVentaId).HasName("PK__DetalleD__6E180FE8967978ED");

            entity.ToTable(tb => tb.HasTrigger("trg_DetalleDevolucionVenta_AfterInsert"));

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal)
                .HasComputedColumnSql("([Cantidad]*[PrecioUnitario])", true)
                .HasColumnType("decimal(21, 4)");

            entity.HasOne(d => d.DetalleVenta).WithMany(p => p.DetalleDevolucionVenta)
                .HasForeignKey(d => d.DetalleVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleDe__Detal__3B40CD36");

            entity.HasOne(d => d.DevolucionVenta).WithMany(p => p.DetalleDevolucionVenta)
                .HasForeignKey(d => d.DevolucionVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleDe__Devol__3A4CA8FD");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleDevolucionVenta)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleDe__Produ__3C34F16F");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasKey(e => e.DetalleVentaId).HasName("PK__DetalleV__340EEDA49BE22E6B");

            entity.ToTable(tb => tb.HasTrigger("trg_DetalleVenta_AfterInsert"));

            entity.HasIndex(e => e.VentaId, "IX_DetalleVenta_Venta");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal)
                .HasComputedColumnSql("([Cantidad]*[PrecioUnitario])", true)
                .HasColumnType("decimal(21, 4)");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleVe__Produ__29221CFB");

            entity.HasOne(d => d.Venta).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetalleVe__Venta__282DF8C2");
        });

        modelBuilder.Entity<DevolucionVenta>(entity =>
        {
            entity.HasKey(e => e.DevolucionVentaId).HasName("PK__Devoluci__0D41C2C2A97C98C1");

            entity.Property(e => e.FechaDevolucion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Motivo).HasMaxLength(300);
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Usuario).WithMany(p => p.DevolucionesVenta)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Devolucio__Usuar__3587F3E0");

            entity.HasOne(d => d.Venta).WithMany(p => p.DevolucionesVenta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Devolucio__Venta__3493CFA7");
        });

        modelBuilder.Entity<Existencia>(entity =>
        {
            entity.HasKey(e => e.ExistenciaId).HasName("PK__Existenc__A23A885E6F29CF87");

            entity.HasIndex(e => new { e.ProductoId, e.SucursalId }, "IX_Existencias_ProductoSucursal");

            entity.HasIndex(e => new { e.ProductoId, e.SucursalId }, "UQ_Existencias").IsUnique();

            entity.Property(e => e.CantidadActual).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Ubicacion).HasMaxLength(40);

            entity.HasOne(d => d.Producto).WithMany(p => p.Existencia)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Existenci__Produ__693CA210");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Existencia)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Existenci__Sucur__6A30C649");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.MarcaId).HasName("PK__Marcas__D5B1CD8B2142E512");

            entity.HasIndex(e => e.Nombre, "UQ__Marcas__75E3EFCF2DED422B").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<MovimientosInventario>(entity =>
        {
            entity.HasKey(e => e.MovimientoId).HasName("PK__Movimien__BF923C2CD37CFEE6");

            entity.ToTable("MovimientosInventario");

            entity.HasIndex(e => e.ProductoId, "IX_MovInventario_Producto");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FechaMovimiento).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Motivo).HasMaxLength(200);
            entity.Property(e => e.ReferenciaTipo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Producto).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__Produ__6EF57B66");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__Sucur__6FE99F9F");

            entity.HasOne(d => d.Usuario).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__Usuar__71D1E811");
        });

        modelBuilder.Entity<PagoVenta>(entity =>
        {
            entity.HasKey(e => e.PagoVentaId).HasName("PK__PagosVen__DFA8BDA9C3EBCF24");

            entity.ToTable(tb => tb.HasTrigger("trg_PagosVenta_AfterInsert"));

            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Monto).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Usuario).WithMany(p => p.PagosVenta)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PagosVent__Usuar__2EDAF651");

            entity.HasOne(d => d.Venta).WithMany(p => p.PagosVenta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PagosVent__Venta__2DE6D218");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.ProductoId).HasName("PK__Producto__A430AEA348FC0959");

            entity.HasIndex(e => e.CodigoBarras, "IX_Productos_CodigoBarras");

            entity.HasIndex(e => e.Sku, "IX_Productos_Sku");

            entity.HasIndex(e => e.Sku, "UQ__Producto__CA1FD3C56ACB9ABF").IsUnique();

            entity.HasIndex(e => e.CodigoBarras, "UQ__Producto__F61589C8E4752DF1").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CantidadMayoreo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CodigoBarras).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.PrecioCompra).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioMayoreo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Sku).HasMaxLength(30);
            entity.Property(e => e.StockMinimo).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productos__Categ__5FB337D6");

            entity.HasOne(d => d.Marca).WithMany(p => p.Productos)
                .HasForeignKey(d => d.MarcaId)
                .HasConstraintName("FK__Productos__Marca__60A75C0F");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.Productos)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productos__Unida__619B8048");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.ProveedorId).HasName("PK__Proveedo__61266A5912B3914D");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Contacto).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.ProductosQueSuministra).HasMaxLength(300);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PK__Roles__F92302F1F5849EBA");

            entity.HasIndex(e => e.Nombre, "UQ__Roles__75E3EFCF5FCDC1AC").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.HasKey(e => e.SucursalId).HasName("PK__Sucursal__6CB482E15B3FD2D4");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasKey(e => e.UnidadMedidaId).HasName("PK__Unidades__339728610910E66D");

            entity.Property(e => e.Abreviatura).HasMaxLength(10);
            entity.Property(e => e.Nombre).HasMaxLength(40);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuarios__2B3DE7B810A941C8");

            entity.HasIndex(e => e.NombreUsuario, "UQ__Usuarios__6B0F5AE01AE40B5A").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.NombreCompleto).HasMaxLength(150);
            entity.Property(e => e.NombreUsuario).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuarios__RolId__5165187F");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.SucursalId)
                .HasConstraintName("FK__Usuarios__Sucurs__52593CB8");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.VentaId).HasName("PK__Ventas__5B4150ACB77D83B2");

            entity.HasIndex(e => e.FechaVenta, "IX_Ventas_Fecha");

            entity.Property(e => e.Descuento).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Completada");
            entity.Property(e => e.FechaVenta).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.NumeroComprobante).HasMaxLength(30);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TipoPago)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Contado");
            entity.Property(e => e.Total)
                .HasComputedColumnSql("([Subtotal]-[Descuento])", true)
                .HasColumnType("decimal(11, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Venta)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Ventas__ClienteI__1CBC4616");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.Venta)
                .HasForeignKey(d => d.CotizacionId)
                .HasConstraintName("FK__Ventas__Cotizaci__1EA48E88");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Venta)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ventas__Sucursal__1BC821DD");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Venta)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ventas__UsuarioI__1DB06A4F");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
