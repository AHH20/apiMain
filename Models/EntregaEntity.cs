using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbarrotesRS.Models
{
    public class EntregaEntity
    {
        [Key]
        public string claveEntrega { get; set; }

        public DateTime fecha_entrega { get; set; }

        public string estado { get; set; } // 'Completa' o 'Incompleta'

        public double total { get; set; }

        public string descripcion { get; set; }

        public string tipo_entrega { get; set; } // 'Empresa' o 'Independiente'

        // Clave Foránea
        public string clavePedido { get; set; }

        public virtual PedidoEntity Pedido { get; set; }
    }
}