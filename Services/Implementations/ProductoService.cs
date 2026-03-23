using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace AbarrotesRS.Services.Implementations
{
    public class ProductosService : IProductosService
    {
        private readonly IProductoRepository _repository;
        private readonly IImagenService _imagenService;

        public ProductosService(IProductoRepository repository, IImagenService imagenService)
        {
            _repository = repository;
            _imagenService = imagenService;
        }

        public async Task<IEnumerable<ProductoEntity>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ProductoEntity?> GetByClaveAsync(string clave)
        {
            return await _repository.GetByIdAsync(clave);
        }

        public async Task<ProductoEntity> CreateAsync(ProductoDTO producto, IFormFile imagen)
        {
            if (string.IsNullOrWhiteSpace(producto.nombre) ||
                string.IsNullOrWhiteSpace(producto.descripcion) ||
                string.IsNullOrWhiteSpace(producto.tipo_producto))
            {
                throw new ArgumentException("Todos los campos principales son obligatorios.");
            }

            if (producto.cantidad < 0) // ✅ permite 0
            {
                throw new ArgumentException("La cantidad no puede ser negativa.");
            }

            if (imagen == null || imagen.Length == 0)
            {
                throw new ArgumentException("El archivo de imagen no puede estar vacío.");
            }

            var urlImagen = await _imagenService.GuardarImagenAsync(imagen);
            producto.ImagenUrl = urlImagen;

            if (producto.tipo_producto == "Individual" && !string.IsNullOrWhiteSpace(producto.claveProveedor))
            {
                throw new ArgumentException("Los productos 'Individuales' no deben tener proveedor.");
            }

            if (producto.tipo_producto != "Individual" && string.IsNullOrWhiteSpace(producto.claveProveedor))
            {
                throw new ArgumentException($"El producto de tipo '{producto.tipo_producto}' requiere un proveedor obligatorio.");
            }

            return await _repository.CreateAsync(producto);
        }

        public async Task<ProductoEntity> UpdateAsync(string clave, ProductoDTO producto, IFormFile? nuevaImagen)
        {
            if (string.IsNullOrWhiteSpace(clave))
            {
                throw new ArgumentException("La clave del producto es necesaria para la actualización.");
            }

            var productoExistente = await _repository.GetByIdAsync(clave);
            if (productoExistente == null)
                throw new Exception($"El producto con clave {clave} no existe.");

            string urlImagen;
            if (nuevaImagen != null && nuevaImagen.Length > 0)
            {
                urlImagen = await _imagenService.GuardarImagenAsync(nuevaImagen);
            }
            else
            {
                urlImagen = productoExistente.Imagen; // ✅ conserva imagen existente
            }

            if (string.IsNullOrWhiteSpace(producto.nombre))
                throw new ArgumentException("El nombre no puede quedar vacío tras la actualización.");

            if (producto.cantidad < 0) // ✅ permite 0
                throw new ArgumentException("La cantidad no puede ser negativa.");

            producto.ImagenUrl = urlImagen; // ✅ asigna al DTO

            if (producto.tipo_producto == "Individual" && !string.IsNullOrWhiteSpace(producto.claveProveedor))
            {
                throw new ArgumentException("Los productos 'Individuales' no deben tener proveedor.");
            }

            if (producto.tipo_producto != "Individual" && string.IsNullOrWhiteSpace(producto.claveProveedor))
            {
                throw new ArgumentException($"El producto de tipo '{producto.tipo_producto}' requiere un proveedor obligatorio.");
            }

            await _repository.UpdateAsync(clave, producto);

            var actualizado = await _repository.GetByIdAsync(clave);
            return actualizado ?? throw new Exception("Error al recuperar el producto tras la actualización.");
        }

        public async Task DeleteAsync(string clave)
        {
            if (string.IsNullOrEmpty(clave))
                throw new ArgumentException("La clave del producto es obligatoria.");

            await _repository.DeleteAsync(clave);
        }
    }
}