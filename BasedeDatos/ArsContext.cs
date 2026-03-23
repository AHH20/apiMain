using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Models;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesRS.BasedeDatos
{
    public class ArsContext : DbContext
    {

        public ArsContext(DbContextOptions<ArsContext> options) : base(options) { }

        public virtual DbSet<ProductoEntity> Productos { get; set; }

        public virtual DbSet<ProveedorEntity> Proveedores { get; set; }

        public virtual DbSet<EmpresaEntity> Empresas { get; set; }
        public virtual DbSet<IndependienteEntity> Independientes { get; set; }

        public virtual DbSet<CategoriaEntity> Categorias { get; set; }

        public virtual DbSet<UnidadMedidaEntity> UnidadMedidas { get; set; }

        public virtual DbSet<UnidadVentaEntity> UnidadVentas { get; set; }

        public virtual DbSet<UnidadCompraEntity> UnidadCompras { get; set; }

        public virtual DbSet<EmpleadoEntity> Empleados { get; set; }
        public virtual DbSet<PedidoEntity> Pedidos { get; set; }
        public virtual DbSet<DetallePedidoEntity> DetallePedido { get; set; }

        public virtual DbSet<EntregaEntity> Entregas{ get; set; }

        public virtual DbSet<EquivalenciaUnidadEntity> EquivalenciasUnidad { get; set; }
        public virtual DbSet<CompraEntity> Compras { get; set; }

        public virtual DbSet<DetalleEntregaEntity> DetalleEntrega { get; set; }

        public DbSet<UsuarioEntity> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductoEntity>(entity =>
            {
                entity.ToTable("Productos");
                entity.HasKey(p => p.claveProducto).HasName("PK_ClaveProducto");

                entity.Property(p => p.claveProducto)
                    .HasColumnType("varchar(18)")
                    .HasDefaultValueSql("generar_clave_producto()");

                entity.Property(p => p.nombre)
                    .HasColumnType("varchar(100)")
                    .IsRequired();

                entity.Property(p => p.descripcion)
                    .HasColumnType("varchar(255)")
                    .IsRequired();

                entity.Property(p => p.precio)
                    .HasColumnType("numeric(10,2)")
                    .IsRequired();

                entity.Property(p => p.margen_ganancia)
                    .HasColumnType("numeric(5,2)")
                    .HasDefaultValue(1.30m);

                entity.Property(p => p.precio_venta)
                    .HasColumnType("numeric(10,2)");

                entity.Property(p => p.codigo_barras)
                    .HasColumnType("varchar(13)");

                entity.Property(p => p.tipo_producto)
                    .HasColumnType("varchar(15)")
                    .IsRequired();

                entity.Property(p => p.cantidad)
                    .HasColumnType("decimal(10,2)");

                entity.Property(p => p.caducidad)
                    .HasColumnType("boolean");

                entity.Property(p => p.estado)
                    .HasColumnType("boolean")
                    .HasDefaultValue(true);

                entity.Property(p => p.Imagen)
                   .HasColumnType("varchar");

                
                entity.HasOne(p => p.Categoria)               // <-- Usamos la propiedad virtual de tu clase
               .WithMany(c => c.Productos)
              .HasForeignKey(p => p.claveCategoria);

                // 2. Relación con Unidad de Medida
                entity.HasOne(p => p.UnidadMedida)           // <-- Referencia directa a la propiedad
                    .WithMany(u => u.Productos)
                    .HasForeignKey(p => p.claveUnidadMedida);

                // 3. Relación con Unidad de Venta
                entity.HasOne(p => p.UnidadVenta)
                    .WithMany(u => u.Productos)
                    .HasForeignKey(p => p.claveUnidadVenta);

                // 4. Relación con Proveedor
                entity.HasOne(p => p.Proveedor)
                    .WithMany(pr => pr.Productos)
                    .HasForeignKey(p => p.claveProveedor);
            });

            modelBuilder.Entity<ProveedorEntity>(entity =>
            {
                entity.ToTable("Proveedores");
                entity.HasKey(p => p.claveProveedor).HasName("PK_ClaveProveedor");

                entity.Property(p => p.claveProveedor).HasColumnType("varchar(18)");
                entity.Property(p => p.direccion).HasColumnType("varchar(255)");
                entity.Property(p => p.telefono).HasColumnType("varchar(15)");
                entity.Property(p => p.tipo_proveedor).HasColumnType("varchar(20)");
            });

            // Configuración de Empresa (Extensión de Proveedor)
            modelBuilder.Entity<EmpresaEntity>(entity =>
            {
                entity.ToTable("Empresas");
                // La clave primaria es también la foránea hacia Proveedor
                entity.HasKey(e => e.claveProveedor);

                entity.Property(e => e.razonSocial).HasColumnType("varchar(150)").IsRequired();
                entity.Property(e => e.rfc).HasColumnType("varchar(13)").IsRequired();

                // Relación 1:1 con Proveedor
                entity.HasOne(e => e.Proveedor)
                      .WithOne()
                      .HasForeignKey<EmpresaEntity>(e => e.claveProveedor)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Independiente (Extensión de Proveedor)
            modelBuilder.Entity<IndependienteEntity>(entity =>
            {
                entity.ToTable("Independientes");
                entity.HasKey(i => i.claveProveedor);

                entity.Property(i => i.nombre).HasColumnType("varchar(100)").IsRequired();
                entity.Property(i => i.apellidoPaterno).HasColumnType("varchar(100)");
                entity.Property(i => i.apellidoMaterno).HasColumnType("varchar(100)");
                entity.Property(i => i.tipoServicio).HasColumnType("varchar(50)");

                // Relación 1:1 con Proveedor
                entity.HasOne(i => i.Proveedor)
                      .WithOne()
                      .HasForeignKey<IndependienteEntity>(i => i.claveProveedor)
                      .OnDelete(DeleteBehavior.Cascade);
            });


            // --- CONFIGURACIÓN DE UNIDAD DE COMPRA ---
            modelBuilder.Entity<UnidadCompraEntity>(entity =>
            {
                // 1. Nombre exacto de la tabla en tu script
                entity.ToTable("UnidadCompras");
                entity.HasKey(u => u.claveUnidadCompra).HasName("PK_ClaveunidadCompra");

                // 2. Configuración de la Clave con función de Postgres
                entity.Property(u => u.claveUnidadCompra)
                    .HasColumnType("varchar(18)")
                    .HasDefaultValueSql("generar_clave_unidadCompra()")
                    .ValueGeneratedOnAdd(); // Importante para que EF no intente mandarlo nulo

                // 3. Mapeo de ENUMS (Cambiamos varchar por el nombre del tipo en Postgres)
                entity.Property(u => u.nombre_unidad)
                    .HasColumnType("tipo_unidad_nuevo")
                    .IsRequired();

                entity.Property(u => u.abreviatura)
                    .HasColumnType("abreviatura_unidad_enum")
                    .IsRequired();

                entity.Property(u => u.tipo_stock)
                    .HasColumnType("tipo_unidad_nuevo")
                    .IsRequired();

                entity.Property(u => u.estado)
                    .HasColumnType("boolean")
                    .HasDefaultValue(true);

            });


            modelBuilder.Entity<CategoriaEntity>(entity =>
            {
                entity.ToTable("Categorias"); // Respetando las mayúsculas de tu script
                entity.HasKey(c => c.claveCategoria).HasName("PK_ClaveCategoria");

                entity.Property(c => c.claveCategoria)
                    .HasColumnType("varchar(18)")
                    .HasDefaultValueSql("generar_clave_Categoria()") // Usamos tu función de Postgres
                    .ValueGeneratedOnAdd(); // Le avisamos a EF que la DB genera este valor

                entity.Property(c => c.nombre)
                    .HasColumnType("varchar(100)")
                    .IsRequired();

                entity.Property(c => c.descripcion)
                    .HasColumnType("varchar(255)")
                    .IsRequired(); // Según tu script, es NOT NULL

                // Relación 1:N con la colección que definiste en el modelo
                entity.HasMany(c => c.Productos)
                    .WithOne(p => p.Categoria)
                    .HasForeignKey(p => p.claveCategoria);
            });


            modelBuilder.Entity<UnidadMedidaEntity>(entity =>
            {
                entity.ToTable("UnidadMedidas");
                entity.HasKey(u => u.claveUnidad).HasName("PK_ClaveUnidad");

                entity.Property(u => u.claveUnidad)
                    .HasColumnType("varchar(18)")
                    .HasDefaultValueSql("generar_clave_unidad()")
                    .ValueGeneratedOnAdd();

                // Mapeo de Enums de Postgres
                // Usamos HasPostgresEnum o simplemente definimos el nombre del tipo en la base de datos
                entity.Property(u => u.nombreUnidad)
                    .HasColumnType("nombre_unidad_enum")
                    .IsRequired();

                entity.Property(u => u.abreviatura)
                    .HasColumnType("abreviatura_unidad_enum")
                    .IsRequired();

                entity.Property(u => u.tipoStock)
                    .HasColumnType("tipo_stock_enum")
                    .IsRequired();

                entity.Property(u => u.estado)
                    .HasColumnType("boolean")
                    .HasDefaultValue(true);

                // Relación 1:N con Productos
                entity.HasMany(u => u.Productos)
                    .WithOne(p => p.UnidadMedida)
                    .HasForeignKey(p => p.claveUnidadMedida);
            });


            // --- CONFIGURACIÓN DE UNIDAD DE VENTAS ---
            modelBuilder.Entity<UnidadVentaEntity>(entity =>
            {
                entity.ToTable("UnidadVentas"); // Coincide con tu CREATE TABLE
                entity.HasKey(u => u.claveUnidadVenta).HasName("PK_ClaveUnidadVenta");

                entity.Property(u => u.claveUnidadVenta)
                    .HasColumnType("varchar(18)")
                    .HasDefaultValueSql("generar_clave_unidad_venta()")
                    .ValueGeneratedOnAdd();

                entity.Property(u => u.nombreUnidad)
                    .HasColumnType("nombre_unidad_venta_enum") // Enum específico de ventas
                    .IsRequired();

                entity.Property(u => u.abreviatura)
                    .HasColumnType("abreviatura_unidad_venta_enum") // Enum específico de ventas
                    .IsRequired();

                entity.Property(u => u.tipoValor)
                    .HasColumnType("tipo_valor_enum") // Enum general de valores
                    .IsRequired();

                entity.Property(u => u.estado)
                    .HasColumnType("boolean")
                    .HasDefaultValue(true);

                // Relación 1:N con Productos
                entity.HasMany(u => u.Productos)
                    .WithOne(p => p.UnidadVenta) // Asumiendo que en ProductoEntity se llama UnidadVenta
                    .HasForeignKey(p => p.claveUnidadVenta);
            });


            modelBuilder.Entity<ProductoProveedorEntity>(entity =>
            {
                entity.ToTable("ProductoProveedor"); // Nombre exacto de tu tabla física

                
                entity.HasKey(pp => new { pp.claveProducto, pp.claveProveedor });

                // 2. Mapeo de Columnas (Blindaje de comillas y nombres)
                entity.Property(pp => pp.claveProducto)
                    .HasColumnName("claveProducto")
                    .HasColumnType("varchar(18)");

                entity.Property(pp => pp.claveProveedor)
                    .HasColumnName("claveProveedor")
                    .HasColumnType("varchar(18)");

                entity.Property(pp => pp.presentacion)
                    .HasColumnName("presentacion")
                    .HasColumnType("varchar(20)")
                    .IsRequired();

                entity.HasOne(pp => pp.Producto)
             .WithMany(p => p.ProductoProveedor) // <--- Este nombre DEBE existir en ProductoEntity
            .HasForeignKey(pp => pp.claveProducto)
              .OnDelete(DeleteBehavior.Cascade);

                // 4. Relación con Proveedor (Muchos Vínculos a 1 Proveedor)
                entity.HasOne(pp => pp.Proveedor)
                    .WithMany() // Si Proveedor no tiene una lista de productos, déjalo vacío así.
                    .HasForeignKey(pp => pp.claveProveedor)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EmpleadoEntity>(entity =>
            {
                entity.ToTable("Empleados"); // Nombre exacto de la tabla física

                // Clave primaria
                entity.HasKey(e => e.claveEmpleado);

                // Mapeo de columnas
                entity.Property(e => e.claveEmpleado)
                    .HasColumnName("claveEmpleado")
                    .HasColumnType("varchar(18)")
                 .HasDefaultValueSql("generar_clave_empleado()");

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasColumnType("varchar(50)")
                    .IsRequired();

                entity.Property(e => e.apellido_paterno)
                    .HasColumnName("apellido_paterno")
                    .HasColumnType("varchar(50)")
                    .IsRequired();

                entity.Property(e => e.apellido_materno)
                    .HasColumnName("apellido_materno")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.telefono)
                    .HasColumnName("telefono")
                    .HasColumnType("varchar(15)")
                    .IsRequired();

                entity.Property(e => e.curp)
                    .HasColumnName("curp")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.HasIndex(e => e.curp)
                    .IsUnique(); // CURP debe ser único

                entity.Property(e => e.estado)
                    .HasColumnName("estado")
                    .HasColumnType("boolean") // Booleano en SQL Server
                    .IsRequired();
            });

            modelBuilder.Entity<PedidoEntity>(entity =>
            {
                entity.ToTable("Pedidos"); // Nombre exacto de la tabla física

                // Clave primaria
                entity.HasKey(p => p.ClavePedido);

                // Mapeo de columnas
                entity.Property(p => p.ClavePedido)
                    .HasColumnName("clavePedido")
                    .HasColumnType("varchar(18)")
                     .HasDefaultValueSql("generar_clave_pedido()");

                entity.Property(p => p.fecha_pedido)
                    .HasColumnName("fecha_pedido")
                    .HasColumnType("timestamp")
                    .IsRequired();

                entity.Property(p => p.estado)
                    .HasColumnName("estado")
                    .HasColumnType("varchar(20)")
                    .IsRequired();

                entity.Property(p => p.observaciones)
                    .HasColumnName("observaciones")
                    .HasColumnType("varchar(150)")
                    .IsRequired();

                entity.Property(p => p.ClaveEmpleado)
                    .HasColumnName("claveEmpleado")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.Property(p => p.tipo_pedido)
                    .HasColumnName("tipo_pedido")
                    .HasColumnType("varchar(20)") // si usas un enum en SQL, aquí lo representas como string
                    .IsRequired();

                entity.Property(p => p.ClaveProveedor)
                    .HasColumnName("claveProveedor")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.Property(p => p.total)
                    .HasColumnName("total")
                    .HasColumnType("numeric(18,2)")
                    .HasDefaultValue(0)
                    .IsRequired();

                // Relaciones
                entity.HasOne(p => p.Empleado)
                    .WithMany(e => e.Pedidos) // Un empleado puede tener muchos pedidos
                    .HasForeignKey(p => p.ClaveEmpleado)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(p => p.Proveedor)
                    .WithMany(pr => pr.Pedidos) // Un proveedor puede tener muchos pedidos
                    .HasForeignKey(p => p.ClaveProveedor)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DetallePedidoEntity>(entity =>
            {
                entity.ToTable("DetallePedido"); // Nombre exacto de la tabla física

                // Clave primaria compuesta
                entity.HasKey(d => new { d.Clavepedido, d.Claveproducto });

                // Mapeo de columnas
                entity.Property(d => d.Clavepedido)
                    .HasColumnName("clavePedido")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.Property(d => d.Claveproducto)
                    .HasColumnName("claveProducto")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.Property(d => d.cantidad)
                    .HasColumnName("cantidad")
                    .HasColumnType("numeric(18,2)")
                    .IsRequired();

                entity.Property(d => d.descripcion)
                    .HasColumnName("descripcion")
                    .HasColumnType("varchar(150)");

                entity.Property(d => d.tipo_detalle)
                    .HasColumnName("tipo_detalle")
                    .HasColumnType("varchar(20)")
                    .IsRequired();

                // Relaciones
                entity.HasOne(d => d.Pedido)
                    .WithMany(p => p.Detalles) // Un pedido puede tener muchos detalles
                    .HasForeignKey(d => d.Clavepedido)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Producto)
                    .WithMany(pr => pr.Detalles) // Un producto puede aparecer en muchos detalles
                    .HasForeignKey(d => d.Claveproducto)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EntregaEntity>(entity =>
            {
                // Nombre de la tabla exacto
                entity.ToTable("Entregas");

                // Primary Key: claveEntrega VARCHAR(18)
                entity.HasKey(e => e.claveEntrega);
                entity.Property(e => e.claveEntrega)
                    .HasColumnName("claveEntrega")
                    .HasColumnType("varchar(18)") // Tipo de dato exacto del SQL
                    .HasDefaultValueSql("generar_clave_entrega()");

                // fecha_entrega TIMESTAMP
                entity.Property(e => e.fecha_entrega)
                    .HasColumnName("fecha_entrega")
                    .HasColumnType("timestamp") // Tipo de dato exacto del SQL
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                // estado VARCHAR(20)
                entity.Property(e => e.estado)
                    .HasColumnName("estado")
                    .HasColumnType("varchar(20)") // Tipo de dato exacto del SQL
                    .IsRequired();

                // total DOUBLE PRECISION
                entity.Property(e => e.total)
                    .HasColumnName("total")
                    .HasColumnType("double precision") // Tipo de dato exacto del SQL
                    .IsRequired();

                // descripcion VARCHAR(255)
                entity.Property(e => e.descripcion)
                    .HasColumnName("descripcion")
                    .HasColumnType("varchar(255)") // Tipo de dato exacto del SQL
                    .IsRequired();

                // tipo_entrega VARCHAR(100)
                entity.Property(e => e.tipo_entrega)
                    .HasColumnName("tipo_entrega")
                    .HasColumnType("varchar(100)") // Tipo de dato exacto del SQL
                    .IsRequired();

                // clavePedido VARCHAR(18) (Foreign Key y Unique)
                entity.Property(e => e.clavePedido)
                    .HasColumnName("clavePedido")
                    .HasColumnType("varchar(18)") // Tipo de dato exacto del SQL
                    .IsRequired();

                // Configuración de la Relación 1:1
                entity.HasOne(e => e.Pedido)
                    .WithOne(p => p.Entrega)
                    .HasForeignKey<EntregaEntity>(e => e.clavePedido)
                    .IsRequired();

                // Aseguramos el UNIQUE para que sea 1:1 real
                entity.HasIndex(e => e.clavePedido).IsUnique();
            });


            modelBuilder.Entity<EquivalenciaUnidadEntity>(entity =>
            {
                entity.ToTable("EquivalenciasUnidad");

                // 1. Clave Primaria Compuesta (PK de dos columnas)
                entity.HasKey(e => new { e.claveProducto, e.claveUnidadCompra });

                // 2. Mapeo de Atributos con tipos de datos SQL exactos
                entity.Property(e => e.claveProducto)
                    .HasColumnName("claveProducto")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.Property(e => e.claveUnidadCompra)
                    .HasColumnName("claveUnidadCompra")
                    .HasColumnType("varchar(18)")
                    .IsRequired();

                entity.Property(e => e.factor_conversion)
                    .HasColumnName("factor_conversion")
                    .HasColumnType("numeric") // Respetamos NUMERIC
                    .IsRequired();

                entity.Property(e => e.unidad_base)
                    .HasColumnName("unidad_base")
                    .HasColumnType("nombre_unidad_enum") // Tu ENUM de Postgres
                    .IsRequired();

                // 3. Configuración de Relaciones N:N (Foreign Keys)
                entity.HasOne(e => e.Producto)
                    .WithMany(p => p.Equivalencias) // Requiere la colección en ProductoEntity
                    .HasForeignKey(e => e.claveProducto)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.UnidadCompra)
                    .WithMany(u => u.Equivalencias) // Requiere la colección en UnidadCompraEntity
                    .HasForeignKey(e => e.claveUnidadCompra)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            // 1. Entidad Padre: Compras
            modelBuilder.Entity<CompraEntity>(entity =>
            {
                entity.ToTable("Compras");
                entity.HasKey(c => c.ClaveCompra).HasName("PK_ClaveCompra");
                entity.Property(c => c.ClaveCompra).HasColumnType("varchar(18)").HasColumnName("ClaveCompra");
                entity.Property(c => c.fecha_compra).HasColumnType("timestamp").HasColumnName("fecha_compra").HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(c => c.tipo_compra).HasColumnType("varchar(20)").HasColumnName("tipo_compra").IsRequired();
                entity.Property(c => c.total).HasColumnType("numeric(10,2)").HasColumnName("total").IsRequired();
                entity.Property(c => c.forma_pago).HasColumnType("varchar(10)").HasColumnName("forma_pago");
                entity.Property(c => c.ClaveEmpleado)
                        .HasColumnType("varchar(18)")
                        .HasColumnName("ClaveEmpleado");
                entity.HasOne(c => c.Empleado)
                        .WithMany()
                        .HasForeignKey(c => c.ClaveEmpleado)
                        .OnDelete(DeleteBehavior.Restrict);
            });

            // 2. Subentidad: CompraPedido
            modelBuilder.Entity<CompraPedidoEntity>(entity =>
            {
                entity.ToTable("comprapedido");
                entity.HasKey(cp => cp.claveCompra).HasName("PK_CompraPedido");
                entity.Property(cp => cp.claveCompra).HasColumnType("varchar(18)").HasColumnName("claveCompra");
                entity.Property(cp => cp.folio).HasColumnType("varchar(18)").HasColumnName("folio");
                entity.Property(cp => cp.factura_proveedor).HasColumnType("varchar(10)").HasColumnName("factura_proveedor");
                entity.Property(cp => cp.claveEntrega).HasColumnType("varchar(18)").HasColumnName("claveEntrega").IsRequired();
                entity.Property(cp => cp.estado_cumplimiento).HasColumnType("varchar(20)").HasColumnName("estado_cumplimiento").IsRequired();
                entity.Property(cp => cp.estado_operativo).HasColumnType("varchar(20)").HasColumnName("estado_operativo").IsRequired();
                entity.HasOne(cp => cp.Compra)
                        .WithOne(c => c.CompraPedido)
                        .HasForeignKey<CompraPedidoEntity>(cp => cp.claveCompra)
                        .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(cp => cp.Entrega)
                        .WithMany()
                        .HasForeignKey(cp => cp.claveEntrega)
                        .OnDelete(DeleteBehavior.Restrict);
            });

            // 3. Subentidad: CompraDirecta
            modelBuilder.Entity<CompraDirectaEntity>(entity =>
            {
                entity.ToTable("compradirecta");
                entity.HasKey(cd => cd.claveCompra).HasName("PK_CompraDirecta");
                entity.Property(cd => cd.claveCompra).HasColumnType("varchar(18)").HasColumnName("claveCompra");
                entity.Property(cd => cd.referencia_pago).HasColumnType("varchar(13)").HasColumnName("referencia_pago");
                entity.Property(cd => cd.documento_referencia).HasColumnType("varchar(13)").HasColumnName("documento_referencia");
                entity.Property(cd => cd.origen).HasColumnType("varchar(20)").HasColumnName("origen").IsRequired();
                entity.Property(cd => cd.estado).HasColumnType("varchar(20)").HasColumnName("estado").IsRequired();
                entity.HasOne(cd => cd.Compra)
                        .WithOne(c => c.CompraDirecta)
                        .HasForeignKey<CompraDirectaEntity>(cd => cd.claveCompra)
                        .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<DetalleEntregaEntity>(entity =>
            {
                // 1. Nombre de la tabla (Exactamente como en Postgres)
                entity.ToTable("DetalleEntrega");
                // 2. Definición de la LLAVE PRIMARIA COMPUESTA (Los 5 jinetes)
                // Esto le dice a EF: "No busques un ID, la identidad es la suma de estos 5"
                entity.HasKey(e => new {
                    e.claveEntrega,
                    e.claveProveedor,
                    e.claveProducto,
                    e.tipo_detalle,
                    e.extra
                });
                // 3. Mapeo explícito de columnas (evita que EF invente nombres)
                entity.Property(e => e.claveEntrega).HasColumnType("varchar(18)").HasColumnName("claveEntrega");
                entity.Property(e => e.claveProveedor).HasColumnType("varchar(18)").HasColumnName("claveProveedor");
                entity.Property(e => e.claveProducto).HasColumnType("varchar(18)").HasColumnName("claveProducto");
                entity.Property(e => e.tipo_detalle).HasColumnType("varchar(20)").HasColumnName("tipo_detalle");
                entity.Property(e => e.claveCompra).HasColumnType("varchar(18)").HasColumnName("claveCompra");
                entity.Property(e => e.claveUnidadCompra).HasColumnType("varchar(18)").HasColumnName("claveUnidadCompra");
                entity.Property(e => e.observaciones).HasColumnType("varchar(255)").HasColumnName("observaciones");
                // 4. Relación con la Entrega (Padre 1)
                entity.HasOne(d => d.Entrega)
                      .WithMany() // O .WithMany(e => e.Detalles) si agregaste la lista en EntregaEntity
                      .HasForeignKey(d => d.claveEntrega)
                      .OnDelete(DeleteBehavior.Restrict);
                // 5. Relación con la Compra (Padre 2)
                entity.HasOne(d => d.Compra)
                      .WithMany()
                      .HasForeignKey(d => d.claveCompra)
                      .OnDelete(DeleteBehavior.Restrict);
                // 6. EL CANDADO: Relación Compuesta con ProductoProveedor
                // Aquí le decimos que use las dos llaves para validar que el proveedor venda el producto
                entity.HasOne(d => d.ProductoProveedor)
                      .WithMany()
                      .HasForeignKey(d => new { d.claveProveedor, d.claveProducto })
                      .HasConstraintName("fk_entrega_producto_proveedor");
                // 7. EL CANDADO: Relación Compuesta con EquivalenciasUnidad
                // Valida que la unidad de medida sea correcta para ese producto
                entity.HasOne(d => d.EquivalenciaUnidad)
                      .WithMany()
                      .HasForeignKey(d => new { d.claveProducto, d.claveUnidadCompra })
                      .HasConstraintName("fk_entrega_unidad_equivalencia");
                // 8. Mapeo de precisión para tipos de datos PostgreSQL
                entity.Property(e => e.cantidad).HasColumnType("numeric").HasColumnName("cantidad");
                entity.Property(e => e.precioUnitario).HasColumnType("numeric(10,2)").HasColumnName("precioUnitario");
                entity.Property(e => e.subtotal).HasColumnType("numeric(12,2)").HasColumnName("subtotal");

                // El campo extra es booleano, EF lo mapea bien a 'boolean' en Postgres
                entity.Property(e => e.extra).HasColumnName("extra").HasDefaultValue(false);
            });

            modelBuilder.Entity<UsuarioEntity>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(u => u.UsuarioId).HasName("PK_UsuarioId");

                entity.Property(u => u.UsuarioId)
                    .HasColumnType("varchar")
                    .HasDefaultValueSql("generar_clave_Usuario()");

                entity.Property(u => u.NombreUsuario)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(u => u.ApellidoPaterno)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(u => u.ApellidoMaterno)
                    .HasColumnType("varchar(70)");// opcional, sin IsRequired

                entity.Property(u => u.Telefono)
                    .HasColumnType("varchar(15)")
                    .IsRequired();

                entity.Property(u => u.CorreoElectronico)
                    .HasColumnType("varchar(150)") // suficiente para la mayoría de casos
                    .IsRequired();

                entity.Property(u => u.Contrasena)
                    .HasColumnType("varchar(256)") // recomendado para almacenar hash
                    .IsRequired();

                entity.Property(u => u.Rol)
                    .HasColumnType("varchar(50)")
                    .IsRequired();

            });
        }
    }
}
