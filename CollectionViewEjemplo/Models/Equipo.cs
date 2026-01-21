
namespace CollectionViewEjemplo.Models
{
    public class Equipo
    {
        public string NombreEquipo {  get; set; } // Nombre del equipo
        public string Liga { get; set; } // Liga a la que pertenece
        public string EquipoUrl { get; set; } // URL del logo del equipo
        public int añoFundacion { get; set; } // Año de fundación del equipo
        public List<Jugador> Jugadores { get; set; }
    }
}
