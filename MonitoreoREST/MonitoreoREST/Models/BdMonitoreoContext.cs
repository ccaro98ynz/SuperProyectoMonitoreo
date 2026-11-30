using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MonitoreoREST.Models;

public partial class BdMonitoreoContext : DbContext
{
    public BdMonitoreoContext()
    {
    }

    public BdMonitoreoContext(DbContextOptions<BdMonitoreoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<CausasDowntime> CausasDowntimes { get; set; }

    public virtual DbSet<Componente> Componentes { get; set; }

    public virtual DbSet<Downtime> Downtimes { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<HorariosEmployee> HorariosEmployees { get; set; }

    public virtual DbSet<Inventario> Inventarios { get; set; }

    public virtual DbSet<LineasProduccion> LineasProduccions { get; set; }

    public virtual DbSet<Maquina> Maquinas { get; set; }

    public virtual DbSet<MaquinasAsignacion> MaquinasAsignacions { get; set; }

    public virtual DbSet<MotivosScrap> MotivosScraps { get; set; }

    public virtual DbSet<OrdenesCompra> OrdenesCompras { get; set; }

    public virtual DbSet<OrdenesCompraDetalle> OrdenesCompraDetalles { get; set; }

    public virtual DbSet<OrdenesProduccion> OrdenesProduccions { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<ProductosComponente> ProductosComponentes { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<ProveedoresComponente> ProveedoresComponentes { get; set; }

    public virtual DbSet<RecepcionDetalle> RecepcionDetalles { get; set; }

    public virtual DbSet<Recepcione> Recepciones { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Scrap> Scraps { get; set; }

    public virtual DbSet<Turno> Turnos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=ConnectionStrings:Monitoreo");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.IdAsistencia).HasName("asistencias_pkey");

            entity.ToTable("asistencias");

            entity.HasIndex(e => e.IdHorario, "uq_asistencia_horario").IsUnique();

            entity.Property(e => e.IdAsistencia)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_asistencia");
            entity.Property(e => e.Entrada).HasColumnName("entrada");
            entity.Property(e => e.IdHorario).HasColumnName("id_horario");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(255)
                .HasColumnName("observaciones");
            entity.Property(e => e.Salida).HasColumnName("salida");

            entity.HasOne(d => d.IdHorarioNavigation).WithOne(p => p.Asistencia)
                .HasForeignKey<Asistencia>(d => d.IdHorario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asistencia_horario");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("categorias_pkey");

            entity.ToTable("categorias");

            entity.Property(e => e.IdCategoria)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_categoria");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CausasDowntime>(entity =>
        {
            entity.HasKey(e => e.IdCausaDowntime).HasName("causas_downtime_pkey");

            entity.ToTable("causas_downtime");

            entity.HasIndex(e => e.Nombre, "causas_downtime_nombre_key").IsUnique();

            entity.Property(e => e.IdCausaDowntime)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_causa_downtime");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Componente>(entity =>
        {
            entity.HasKey(e => e.IdComponente).HasName("componentes_pkey");

            entity.ToTable("componentes");

            entity.HasIndex(e => e.Codigo, "componentes_codigo_key").IsUnique();

            entity.Property(e => e.IdComponente)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_componente");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.ImagenUrl)
                .HasMaxLength(255)
                .HasColumnName("imagen_url");
            entity.Property(e => e.Marca)
                .HasMaxLength(100)
                .HasColumnName("marca");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.StockMaximo)
                .HasPrecision(14, 3)
                .HasColumnName("stock_maximo");
            entity.Property(e => e.StockMinimo)
                .HasPrecision(14, 3)
                .HasColumnName("stock_minimo");
            entity.Property(e => e.UnidadMedida)
                .HasMaxLength(20)
                .HasColumnName("unidad_medida");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Componentes)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_componentes_categorias");
        });

        modelBuilder.Entity<Downtime>(entity =>
        {
            entity.HasKey(e => e.IdDowntime).HasName("downtime_pkey");

            entity.ToTable("downtime");

            entity.Property(e => e.IdDowntime)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_downtime");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("now()")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.HoraFin).HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio).HasColumnName("hora_inicio");
            entity.Property(e => e.IdCausaDowntime).HasColumnName("id_causa_downtime");
            entity.Property(e => e.IdMaquina).HasColumnName("id_maquina");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(255)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdCausaDowntimeNavigation).WithMany(p => p.Downtimes)
                .HasForeignKey(d => d.IdCausaDowntime)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_downtime_causa");

            entity.HasOne(d => d.IdMaquinaNavigation).WithMany(p => p.Downtimes)
                .HasForeignKey(d => d.IdMaquina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_downtime_maquina");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("employees_pkey");

            entity.ToTable("employees");

            entity.HasIndex(e => e.Email, "employees_email_key").IsUnique();

            entity.Property(e => e.EmployeeId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("employee_id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.RolId).HasColumnName("rol_id");

            entity.HasOne(d => d.Rol).WithMany(p => p.Employees)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employees_rol");
        });

        modelBuilder.Entity<HorariosEmployee>(entity =>
        {
            entity.HasKey(e => e.IdHorario).HasName("horarios_employees_pkey");

            entity.ToTable("horarios_employees");

            entity.HasIndex(e => new { e.IdEmpleado, e.Fecha }, "uq_horario_empleado_fecha")
                .IsUnique()
                .HasFilter("(activo = true)");

            entity.Property(e => e.IdHorario)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_horario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("fecha");
            entity.Property(e => e.IdEmpleado).HasColumnName("id_empleado");
            entity.Property(e => e.IdTurno).HasColumnName("id_turno");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.HorariosEmployees)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_horario_empleado");

            entity.HasOne(d => d.IdTurnoNavigation).WithMany(p => p.HorariosEmployees)
                .HasForeignKey(d => d.IdTurno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_horario_turno");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasKey(e => e.IdInventario).HasName("inventario_pkey");

            entity.ToTable("inventario");

            entity.HasIndex(e => e.IdComponente, "inventario_id_componente_key").IsUnique();

            entity.Property(e => e.IdInventario)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_inventario");
            entity.Property(e => e.CantidadDisponible)
                .HasPrecision(14, 3)
                .HasColumnName("cantidad_disponible");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.IdComponente).HasColumnName("id_componente");

            entity.HasOne(d => d.IdComponenteNavigation).WithOne(p => p.Inventario)
                .HasForeignKey<Inventario>(d => d.IdComponente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inventario_componente");
        });

        modelBuilder.Entity<LineasProduccion>(entity =>
        {
            entity.HasKey(e => e.IdLinea).HasName("lineas_produccion_pkey");

            entity.ToTable("lineas_produccion");

            entity.Property(e => e.IdLinea)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_linea");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Maquina>(entity =>
        {
            entity.HasKey(e => e.IdMaquina).HasName("maquinas_pkey");

            entity.ToTable("maquinas");

            entity.Property(e => e.IdMaquina)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_maquina");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdLinea).HasColumnName("id_linea");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdLineaNavigation).WithMany(p => p.Maquinas)
                .HasForeignKey(d => d.IdLinea)
                .HasConstraintName("maquinas_id_linea_fkey");
        });

        modelBuilder.Entity<MaquinasAsignacion>(entity =>
        {
            entity.HasKey(e => e.IdMaquinaAsignacion).HasName("maquinas_asignacion_pkey");

            entity.ToTable("maquinas_asignacion");

            entity.Property(e => e.IdMaquinaAsignacion)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_maquina_asignacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("now()")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.IdEmpleadoAsignado).HasColumnName("id_empleado_asignado");
            entity.Property(e => e.IdMaquina).HasColumnName("id_maquina");

            entity.HasOne(d => d.IdEmpleadoAsignadoNavigation).WithMany(p => p.MaquinasAsignacions)
                .HasForeignKey(d => d.IdEmpleadoAsignado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_id_empleado");

            entity.HasOne(d => d.IdMaquinaNavigation).WithMany(p => p.MaquinasAsignacions)
                .HasForeignKey(d => d.IdMaquina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_id_maquina");
        });

        modelBuilder.Entity<MotivosScrap>(entity =>
        {
            entity.HasKey(e => e.IdMotivoScrap).HasName("motivos_scrap_pkey");

            entity.ToTable("motivos_scrap");

            entity.HasIndex(e => e.Nombre, "motivos_scrap_nombre_key").IsUnique();

            entity.Property(e => e.IdMotivoScrap)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_motivo_scrap");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<OrdenesCompra>(entity =>
        {
            entity.HasKey(e => e.IdOrdenCompra).HasName("ordenes_compra_pkey");

            entity.ToTable("ordenes_compra");

            entity.HasIndex(e => e.FolioOrden, "ordenes_compra_folio_orden_key").IsUnique();

            entity.Property(e => e.IdOrdenCompra)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_orden_compra");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pendiente'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaEsperadaRecibo).HasColumnName("fecha_esperada_recibo");
            entity.Property(e => e.FechaOrden)
                .HasDefaultValueSql("now()")
                .HasColumnName("fecha_orden");
            entity.Property(e => e.FechaRecibo).HasColumnName("fecha_recibo");
            entity.Property(e => e.FolioOrden)
                .HasMaxLength(50)
                .HasColumnName("folio_orden");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.OrdenesCompras)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ordenes_proveedores");
        });

        modelBuilder.Entity<OrdenesCompraDetalle>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("ordenes_compra_detalle_pkey");

            entity.ToTable("ordenes_compra_detalle");

            entity.Property(e => e.IdDetalle)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_detalle");
            entity.Property(e => e.CantidadOrdenada).HasColumnName("cantidad_ordenada");
            entity.Property(e => e.IdComponente).HasColumnName("id_componente");
            entity.Property(e => e.IdOrdenCompra).HasColumnName("id_orden_compra");
            entity.Property(e => e.PrecioUnitario)
                .HasPrecision(12, 2)
                .HasColumnName("precio_unitario");

            entity.HasOne(d => d.IdComponenteNavigation).WithMany(p => p.OrdenesCompraDetalles)
                .HasForeignKey(d => d.IdComponente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_componente");

            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.OrdenesCompraDetalles)
                .HasForeignKey(d => d.IdOrdenCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_orden");
        });

        modelBuilder.Entity<OrdenesProduccion>(entity =>
        {
            entity.HasKey(e => e.IdOrdenProduccion).HasName("ordenes_produccion_pkey");

            entity.ToTable("ordenes_produccion");

            entity.HasIndex(e => e.Folio, "ordenes_produccion_folio_key").IsUnique();

            entity.Property(e => e.IdOrdenProduccion)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_orden_produccion");
            entity.Property(e => e.CantidadPlaneada).HasColumnName("cantidad_planeada");
            entity.Property(e => e.CantidadProducida).HasColumnName("cantidad_producida");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDIENTE'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("now()")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.Folio)
                .HasMaxLength(50)
                .HasColumnName("folio");
            entity.Property(e => e.IdLineaProduccion).HasColumnName("id_linea_produccion");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");

            entity.HasOne(d => d.IdLineaProduccionNavigation).WithMany(p => p.OrdenesProduccions)
                .HasForeignKey(d => d.IdLineaProduccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_op_linea");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.OrdenesProduccions)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_op_producto");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("productos_pkey");

            entity.ToTable("productos");

            entity.HasIndex(e => e.Codigo, "productos_codigo_key").IsUnique();

            entity.Property(e => e.IdProducto)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_producto");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PrecioVenta)
                .HasPrecision(12, 2)
                .HasColumnName("precio_venta");
        });

        modelBuilder.Entity<ProductosComponente>(entity =>
        {
            entity.HasKey(e => new { e.IdProducto, e.IdComponente }).HasName("pk_productos_componentes");

            entity.ToTable("productos_componentes");

            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdComponente).HasColumnName("id_componente");
            entity.Property(e => e.CantidadRequerida).HasColumnName("cantidad_requerida");

            entity.HasOne(d => d.IdComponenteNavigation).WithMany(p => p.ProductosComponentes)
                .HasForeignKey(d => d.IdComponente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pc_componente");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.ProductosComponentes)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pc_producto");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("proveedores_pkey");

            entity.ToTable("proveedores");

            entity.HasIndex(e => e.Codigo, "proveedores_codigo_key").IsUnique();

            entity.Property(e => e.IdProveedor)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_proveedor");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<ProveedoresComponente>(entity =>
        {
            entity.HasKey(e => new { e.IdProveedor, e.IdComponente }).HasName("pk_proveedores_componentes");

            entity.ToTable("proveedores_componentes");

            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.IdComponente).HasColumnName("id_componente");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CodigoProveedor)
                .HasMaxLength(100)
                .HasColumnName("codigo_proveedor");
            entity.Property(e => e.Precio)
                .HasPrecision(12, 2)
                .HasColumnName("precio");

            entity.HasOne(d => d.IdComponenteNavigation).WithMany(p => p.ProveedoresComponentes)
                .HasForeignKey(d => d.IdComponente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_componente");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.ProveedoresComponentes)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_proveedor");
        });

        modelBuilder.Entity<RecepcionDetalle>(entity =>
        {
            entity.HasKey(e => e.IdRecepcionDetalle).HasName("recepcion_detalle_pkey");

            entity.ToTable("recepcion_detalle");

            entity.Property(e => e.IdRecepcionDetalle)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_recepcion_detalle");
            entity.Property(e => e.CantidadMerma)
                .HasPrecision(14, 3)
                .HasColumnName("cantidad_merma");
            entity.Property(e => e.CantidadRechazada)
                .HasPrecision(14, 3)
                .HasColumnName("cantidad_rechazada");
            entity.Property(e => e.CantidadRecibida)
                .HasPrecision(14, 3)
                .HasColumnName("cantidad_recibida");
            entity.Property(e => e.EstadoQa)
                .HasMaxLength(30)
                .HasColumnName("estado_qa");
            entity.Property(e => e.IdComponente).HasColumnName("id_componente");
            entity.Property(e => e.IdDetalleOrden).HasColumnName("id_detalle_orden");
            entity.Property(e => e.IdRecepcion).HasColumnName("id_recepcion");
            entity.Property(e => e.NumeroBatch)
                .HasMaxLength(100)
                .HasColumnName("numero_batch");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdComponenteNavigation).WithMany(p => p.RecepcionDetalles)
                .HasForeignKey(d => d.IdComponente)
                .HasConstraintName("fk_recepcion_detalle_componente");

            entity.HasOne(d => d.IdDetalleOrdenNavigation).WithMany(p => p.RecepcionDetalles)
                .HasForeignKey(d => d.IdDetalleOrden)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recepcion_detalle_orden");

            entity.HasOne(d => d.IdRecepcionNavigation).WithMany(p => p.RecepcionDetalles)
                .HasForeignKey(d => d.IdRecepcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recepcion_detalle_recepcion");
        });

        modelBuilder.Entity<Recepcione>(entity =>
        {
            entity.HasKey(e => e.IdRecepcion).HasName("recepciones_pkey");

            entity.ToTable("recepciones");

            entity.Property(e => e.IdRecepcion)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_recepcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasColumnName("estado");
            entity.Property(e => e.FechaRecepcion)
                .HasDefaultValueSql("now()")
                .HasColumnName("fecha_recepcion");
            entity.Property(e => e.IdOrdenCompra).HasColumnName("id_orden_compra");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdOrdenCompraNavigation).WithMany(p => p.Recepciones)
                .HasForeignKey(d => d.IdOrdenCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recepciones_orden");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Nombre, "roles_nombre_key").IsUnique();

            entity.Property(e => e.RolId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("rol_id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Scrap>(entity =>
        {
            entity.HasKey(e => e.IdScrap).HasName("scrap_pkey");

            entity.ToTable("scrap");

            entity.Property(e => e.IdScrap)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_scrap");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("now()")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdMaquina).HasColumnName("id_maquina");
            entity.Property(e => e.IdMotivoScrap).HasColumnName("id_motivo_scrap");
            entity.Property(e => e.IdOrdenProduccion).HasColumnName("id_orden_produccion");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(255)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.IdMaquinaNavigation).WithMany(p => p.Scraps)
                .HasForeignKey(d => d.IdMaquina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_scrap_maquina");

            entity.HasOne(d => d.IdMotivoScrapNavigation).WithMany(p => p.Scraps)
                .HasForeignKey(d => d.IdMotivoScrap)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_scrap_motivo");

            entity.HasOne(d => d.IdOrdenProduccionNavigation).WithMany(p => p.Scraps)
                .HasForeignKey(d => d.IdOrdenProduccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_scrap_orden");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(e => e.IdTurno).HasName("turnos_pkey");

            entity.ToTable("turnos");

            entity.Property(e => e.IdTurno)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_turno");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.HoraFin)
                .HasDefaultValueSql("'14:00:00'::time without time zone")
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasDefaultValueSql("'06:00:00'::time without time zone")
                .HasColumnName("hora_inicio");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
