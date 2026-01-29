using SQLite;

namespace CollectionViewEjemplo.Models
{
    [Table("Jugador")]
    public class Jugador
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int EquipoId { get; set; } 
        public string Nombre { get; set; }
        public string Posicion { get; set; }
        public int Dorsal { get; set; }
    }


}
