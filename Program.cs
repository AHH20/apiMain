using AbarrotesRS.BasedeDatos; // Aquí usas tu propio namespace
using AbarrotesRS.Repositories;
using AbarrotesRS.Interfaces;     // <--- Esta falta para reconocer IEntregaRepository
using AbarrotesRS.Repositories.Implementations;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services;
using AbarrotesRS.Services.Implementations;
using AbarrotesRS.Services.Interface;
using AbarrotesRS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using AbarrotesRS.Repositories.Interfaces;





var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ArsContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnectionString"))
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging()
);

builder.Services.AddScoped<IUnidadMedidaService,UnidadMedidaService>();
builder.Services.AddScoped<IUnidadMedidaRepository, UnidadMedidaRepository>();
builder.Services.AddScoped<IUnidadVentaRepository, UnidadVentaRepository>();
builder.Services.AddScoped<IUnidadVentaService, UnidadVentaService>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductosService, ProductosService>();    
builder.Services.AddScoped<IImagenService, ImagenService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<IDetallePedidoRepository, DetallePedidoRepository>();
builder.Services.AddScoped<IDetallePedidoService, DetallePedidoService>();
builder.Services.AddScoped<IUnidadCompraService, UnidadCompraService>();
builder.Services.AddScoped<IUnidadCompraRepository, UnidadCompraRepository>();
builder.Services.AddScoped<IEntregaService, EntregaService>();
builder.Services.AddScoped<IEntregaRepository, EntregaRepository>();
builder.Services.AddScoped<IEquivalenciaUnidadRepository, EquivalenciaUnidadRepository>();
builder.Services.AddScoped<IEquivalenciaUnidadService, EquivalenciaUnidadService>();
// Registro de Compras (Repositorio y Servicio)
builder.Services.AddScoped<ICompraRepository, CompraRepository>();
builder.Services.AddScoped<ICompraService, CompraService>();

builder.Services.AddScoped<IDetalleEntregaRepository, DetalleEntregaRepository>();
builder.Services.AddScoped<IDetalleEntregaService, DetalleEntregaService>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ILoginService, LoginService>();

builder.Services.AddHttpContextAccessor();



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();







app.UseCors();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();
app.Run();
