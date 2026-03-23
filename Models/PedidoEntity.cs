using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.Models;

public class PedidoEntity
{
    public string ClavePedido { get; set; }
    public DateTime fecha_pedido { get; set; }
    public string estado { get; set; }
    public string observaciones { get; set; }
    public string ClaveEmpleado { get; set; }
    public  string tipo_pedido { get; set; }
    public string ClaveProveedor { get; set; }
    public decimal total { get; set; }

    public EmpleadoEntity Empleado { get; set; }
    public ProveedorEntity Proveedor { get; set; }

    public ICollection<DetallePedidoEntity> Detalles { get; set; }

    public virtual EntregaEntity? Entrega { get; set; }
}