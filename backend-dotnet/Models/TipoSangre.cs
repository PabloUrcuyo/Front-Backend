
namespace backend_dotnet.Models
{
    public class TipoSangre
    {
        public int IdTipoSangre { get; set; }
        public string Sangre { get; set; }
        public List<Estudiante> Estudiantes { get; set; }
    }
}
