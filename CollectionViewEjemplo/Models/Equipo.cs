
using System.ComponentModel.DataAnnotations.Schema;
using SQLite;

namespace CollectionViewEjemplo.Models
{
    [SQLite.Table("Equipo")]
    public class Equipo
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }

        public string NombreEquipo { get; set; }
        public string Liga { get; set; }
        public string EquipoUrl { get; set; }
        public int añoFundacion { get; set; }

        [Ignore]
        public List<Jugador> Jugadores { get; set; }
    }

}
