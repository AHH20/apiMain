namespace AbarrotesRS.DTO
{
    // Este DTO se usa solo para el transporte de datos hacia el SP
    public class ProveedorCreateDTO
    {
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string tipo_proveedor { get; set; } // 'EMPRESA' o 'INDEPENDIENTE'
        public bool estado { get; set; } = true;

        // Campos de Empresa
        public string? razonSocial { get; set; }
        public string? rfc { get; set; }

        // Campos de Independiente
        public string? nombre { get; set; }
        public string? apellidoPaterno { get; set; }
        public string? apellidoMaterno { get; set; }
        public string? tipoServicio { get; set; }
    }

    public class ProveedorResponseDTO
    {
        public string claveProveedor { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string tipo_proveedor { get; set; }

        public string? razonSocial { get; set; }
        public string? rfc { get; set; }

        public string? nombre { get; set; }
        public string? apellidoPaterno { get; set; }
        public string? apellidoMaterno { get; set; }
        public string? tipoServicio { get; set; }
    }
}