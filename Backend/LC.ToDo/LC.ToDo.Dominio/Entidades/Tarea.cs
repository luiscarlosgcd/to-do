using LC.ToDo.Dominio.Entidades.Base;
using LC.ToDo.Dominio.EstatusYTipos;

namespace LC.ToDo.Dominio.Entidades
{
    public class Tarea : Entity
    {
        public Guid TareaId { get; }
        public string Titulo { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public EstatusTarea Estatus { get; set; }
        public Prioridad Prioridad { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime FechaLimite { get; set; } // Fecha de entrega
        protected Tarea() { }
    }
}
