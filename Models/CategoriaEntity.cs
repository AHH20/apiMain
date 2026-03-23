using AbarrotesRS.BasedeDatos.Models;

namespace AbarrotesRS.Models
{
    public class CategoriaEntity
    {
        public string claveCategoria { get; set; }

        public string nombre { get; set; }

        public string descripcion { get; set; }

        public virtual ICollection<ProductoEntity> Productos { get; set; } = new List<ProductoEntity>();

    }
}
