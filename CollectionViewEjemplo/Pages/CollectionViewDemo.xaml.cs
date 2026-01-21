using CollectionViewEjemplo.Models;

namespace CollectionViewEjemplo.Pages;


public partial class CollectionViewDemo : ContentPage
{
    private List<Equipo> _todosLosEquipos;

    public CollectionViewDemo()
    {
        InitializeComponent();

        // Cargar los datos de los equipos
        _todosLosEquipos = GetEquipos();
        collectionView.ItemsSource = _todosLosEquipos;
    }

    // Metodo para filtrar por liga
    private void FiltrarPorLiga(string liga)
    {
        collectionView.ItemsSource = _todosLosEquipos
            .Where(e => e.Liga == liga)
            .ToList();
    }
    // Metodo para obtener la lista de equipos
    private List<Equipo> GetEquipos()
    {
        return new List<Equipo>
        {
            //Equipos de la Premier League

            new Equipo{
                NombreEquipo = "Manchester United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/33.png",
                añoFundacion = 1878,
                Jugadores = JugadoresBasicos(
                    "André Onana",
                    "Lisandro Martínez",
                    "Bruno Fernandes",
                    "Marcus Rashford"
                )
            },

            new Equipo{
                NombreEquipo = "Newcastle United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/34.png",
                añoFundacion = 1892,
                Jugadores = JugadoresBasicos(
                    "Nick Pope",
                    "Kieran Trippier",
                    "Bruno Guimarães",
                    "Alexander Isak"
                )
            },

            new Equipo{
                NombreEquipo = "Bournemouth",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/35.png",
                añoFundacion = 1899,
                Jugadores = JugadoresBasicos(
                    "Neto",
                    "Marcos Senesi",
                    "Lewis Cook",
                    "Dominic Solanke"
                )
            },

            new Equipo{
                NombreEquipo = "Fulham",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/36.png",
                añoFundacion = 1879,
                Jugadores = JugadoresBasicos(
                    "Bernd Leno",
                    "Tosin Adarabioyo",
                    "João Palhinha",
                    "Raúl Jiménez"
                )
            },

            new Equipo{
                NombreEquipo = "Wolverhampton Wanderers",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/39.png",
                añoFundacion = 1877,
                Jugadores = JugadoresBasicos(
                    "José Sá",
                    "Max Kilman",
                    "Rúben Neves",
                    "Pedro Neto"
                )
            },

            new Equipo{
                NombreEquipo = "Liverpool",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/40.png",
                añoFundacion = 1892,
                Jugadores = JugadoresBasicos(
                    "Alisson Becker",
                    "Virgil van Dijk",
                    "Dominik Szoboszlai",
                    "Mohamed Salah"
                )
            },

            new Equipo{
                NombreEquipo = "Sunderland AFC",
                Liga = "Premier League",
                EquipoUrl = "https://r2.thesportsdb.com/images/media/team/badge/tprtus1448813498.png",
                añoFundacion = 1879,
                Jugadores = JugadoresBasicos(
                    "Anthony Patterson",
                    "Luke O'Nien",
                    "Dan Neil",
                    "Jack Clarke"
                )
            },

            new Equipo{
                NombreEquipo = "Arsenal",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/42.png",
                añoFundacion = 1886,
                Jugadores = JugadoresBasicos(
                    "David Raya",
                    "William Saliba",
                    "Martin Ødegaard",
                    "Bukayo Saka"
                )
            },

            new Equipo{
                NombreEquipo = "Burnley",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/44.png",
                añoFundacion = 1882,
                Jugadores = JugadoresBasicos(
                    "James Trafford",
                    "Jordan Beyer",
                    "Josh Brownhill",
                    "Lyle Foster"
                )
            },

            new Equipo{
                NombreEquipo = "Everton",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/45.png",
                añoFundacion = 1878,
                Jugadores = JugadoresBasicos(
                    "Jordan Pickford",
                    "James Tarkowski",
                    "Abdoulaye Doucouré",
                    "Dominic Calvert-Lewin"
                )
            },

            new Equipo{
                NombreEquipo = "Tottenham Hotspur",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/47.png",
                añoFundacion = 1882,
                Jugadores = JugadoresBasicos(
                    "Guglielmo Vicario",
                    "Cristian Romero",
                    "James Maddison",
                    "Heung-min Son"
                )
            },

            new Equipo{
                NombreEquipo = "West Ham United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/48.png",
                añoFundacion = 1895,
                Jugadores = JugadoresBasicos(
                    "Alphonse Areola",
                    "Kurt Zouma",
                    "Lucas Paquetá",
                    "Jarrod Bowen"
                )
            },

            new Equipo{
                NombreEquipo = "Chelsea",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/49.png",
                añoFundacion = 1905,
                Jugadores = JugadoresBasicos(
                    "Robert Sánchez",
                    "Thiago Silva",
                    "Enzo Fernández",
                    "Nicolas Jackson"
                )
            },

            new Equipo{
                NombreEquipo = "Manchester City",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/50.png",
                añoFundacion = 1880,
                Jugadores = JugadoresBasicos(
                    "Ederson",
                    "Rúben Dias",
                    "Kevin De Bruyne",
                    "Erling Haaland"
                )
            },

            new Equipo{
                NombreEquipo = "Brighton & Hove Albion",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/51.png",
                añoFundacion = 1901,
                Jugadores = JugadoresBasicos(
                    "Jason Steele",
                    "Lewis Dunk",
                    "Pascal Groß",
                    "João Pedro"
                )
            },

            new Equipo{
                NombreEquipo = "Crystal Palace",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/52.png",
                añoFundacion = 1905,
                Jugadores = JugadoresBasicos(
                    "Sam Johnstone",
                    "Marc Guéhi",
                    "Eberechi Eze",
                    "Michael Olise"
                )
            },

            new Equipo{
                NombreEquipo = "Brentford",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/55.png",
                añoFundacion = 1889,
                Jugadores = JugadoresBasicos(
                    "Mark Flekken",
                    "Ethan Pinnock",
                    "Christian Nørgaard",
                    "Ivan Toney"
                )
            },

            new Equipo{
                NombreEquipo = "Leeds United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/63.png",
                añoFundacion = 1919,
                Jugadores = JugadoresBasicos(
                    "Illan Meslier",
                    "Pascal Struijk",
                    "Tyler Adams",
                    "Patrick Bamford"
                )
            },

            new Equipo{
                NombreEquipo = "Nottingham Forest",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/65.png",
                añoFundacion = 1865,
                Jugadores = JugadoresBasicos(
                    "Matt Turner",
                    "Murillo",
                    "Morgan Gibbs-White",
                    "Taiwo Awoniyi"
                )
            },

            new Equipo{
                NombreEquipo = "Aston Villa",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/66.png",
                añoFundacion = 1874,
                Jugadores = JugadoresBasicos(
                    "Emiliano Martínez",
                    "Ezri Konsa",
                    "Douglas Luiz",
                    "Ollie Watkins"
                )
            },

            //Equipos de LaLiga (imagenes locales)

            new Equipo{
                NombreEquipo="FC Barcelona",
                Liga="LaLiga",
                EquipoUrl="barcelona.png",
                añoFundacion=1899,
                Jugadores = JugadoresBasicos(
                    "Marc-André ter Stegen",
                    "Ronald Araújo",
                    "Pedri",
                    "Robert Lewandowski"
                )
            },

            new Equipo{
                NombreEquipo="Real Madrid",
                Liga="LaLiga",
                EquipoUrl="real_madrid.png",
                añoFundacion=1902,
                Jugadores = JugadoresBasicos(
                    "Thibaut Courtois",
                    "Dani Carvajal",
                    "Jude Bellingham",
                    "Vinícius Jr."
                )
            },

            new Equipo{
                NombreEquipo="Atlético de Madrid",
                Liga="LaLiga",
                EquipoUrl="atletico.png",
                añoFundacion=1903,
                Jugadores = JugadoresBasicos(
                    "Jan Oblak",
                    "José María Giménez",
                    "Koke",
                    "Antoine Griezmann"
                )
            },

            new Equipo{
                NombreEquipo="Sevilla FC",
                Liga="LaLiga",
                EquipoUrl="sevilla.png",
                añoFundacion=1890,
                Jugadores = JugadoresBasicos(
                    "Marko Dmitrović",
                    "Sergio Ramos",
                    "Ivan Rakitić",
                    "Youssef En-Nesyri"
                )
            },

            new Equipo{
                NombreEquipo="Valencia CF",
                Liga="LaLiga",
                EquipoUrl="valencia.png",
                añoFundacion=1919,
                Jugadores = JugadoresBasicos(
                    "Giorgi Mamardashvili",
                    "José Gayà",
                    "Pepelu",
                    "Hugo Duro"
                )
            },

            new Equipo{
                NombreEquipo="Athletic Club",
                Liga="LaLiga",
                EquipoUrl="athletic_club.png",
                añoFundacion=1898,
                Jugadores = JugadoresBasicos(
                    "Unai Simón",
                    "Yeray Álvarez",
                    "Oihan Sancet",
                    "Iñaki Williams"
                )
            },

            new Equipo{
                NombreEquipo="Real Sociedad",
                Liga="LaLiga",
                EquipoUrl="real_sociedad.png",
                añoFundacion=1909,
                Jugadores = JugadoresBasicos(
                    "Álex Remiro",
                    "Robin Le Normand",
                    "Mikel Merino",
                    "Mikel Oyarzabal"
                )
            },

            new Equipo{
                NombreEquipo="Villarreal CF",
                Liga="LaLiga",
                EquipoUrl="villarreal.png",
                añoFundacion=1923,
                Jugadores = JugadoresBasicos(
                    "Gerónimo Rulli",
                    "Raúl Albiol",
                    "Dani Parejo",
                    "Gerard Moreno"
                )
            },

            new Equipo{
                NombreEquipo="Real Betis",
                Liga="LaLiga",
                EquipoUrl="betis.png",
                añoFundacion=1907,
                Jugadores = JugadoresBasicos(
                    "Rui Silva",
                    "Germán Pezzella",
                    "Isco",
                    "Borja Iglesias"
                )
            },

            new Equipo{
                NombreEquipo="Celta de Vigo",
                Liga="LaLiga",
                EquipoUrl="celta.png",
                añoFundacion=1923,
                Jugadores = JugadoresBasicos(
                    "Iván Villar",
                    "Óscar Mingueza",
                    "Fran Beltrán",
                    "Iago Aspas"
                )
            },

            new Equipo{
                NombreEquipo="Getafe CF",
                Liga="LaLiga",
                EquipoUrl="getafe.png",
                añoFundacion=1983,
                Jugadores = JugadoresBasicos(
                    "David Soria",
                    "Djené Dakonam",
                    "Mauro Arambarri",
                    "Borja Mayoral"
                )
            },

            new Equipo{
                NombreEquipo="Girona FC",
                Liga="LaLiga",
                EquipoUrl="girona.png",
                añoFundacion=1930,
                Jugadores = JugadoresBasicos(
                    "Paulo Gazzaniga",
                    "Daley Blind",
                    "Aleix García",
                    "Artem Dovbyk"
                )
            },

            new Equipo{
                NombreEquipo="Rayo Vallecano",
                Liga="LaLiga",
                EquipoUrl="rayo_vallecano.png",
                añoFundacion=1924,
                Jugadores = JugadoresBasicos(
                    "Stole Dimitrievski",
                    "Florian Lejeune",
                    "Óscar Trejo",
                    "Álvaro García"
                )
            },

            new Equipo{
                NombreEquipo="Deportivo Alavés",
                Liga="LaLiga",
                EquipoUrl="alaves.png",
                añoFundacion=1921,
                Jugadores = JugadoresBasicos(
                    "Antonio Sivera",
                    "Rubén Duarte",
                    "Antonio Blanco",
                    "Luis Rioja"
                )
            },

            new Equipo{
                NombreEquipo="Espanyol",
                Liga="LaLiga",
                EquipoUrl="espanyol.png",
                añoFundacion=1900,
                Jugadores = JugadoresBasicos(
                    "Fernando Pacheco",
                    "Leandro Cabrera",
                    "Keidi Bare",
                    "Javi Puado"
                )
            },

            new Equipo{
                NombreEquipo="Elche CF",
                Liga="LaLiga",
                EquipoUrl="elche.png",
                añoFundacion=1923,
                Jugadores = JugadoresBasicos(
                    "Edgar Badía",
                    "Diego González",
                    "Fidel",
                    "Lucas Boyé"
                )
            },

            new Equipo{
                NombreEquipo="Levante UD",
                Liga="LaLiga",
                EquipoUrl="levante.png",
                añoFundacion=1909,
                Jugadores = JugadoresBasicos(
                    "Dani Cárdenas",
                    "Rúber Pier",
                    "Pepelu",
                    "Mohamed Bouldini"
                )
            },

            new Equipo{
                NombreEquipo="RCD Mallorca",
                Liga="LaLiga",
                EquipoUrl="mallorca.png",
                añoFundacion=1916,
                Jugadores = JugadoresBasicos(
                    "Predrag Rajković",
                    "Antonio Raíllo",
                    "Dani Rodríguez",
                    "Vedat Muriqi"
                )
            },

            new Equipo{
                NombreEquipo="CA Osasuna",
                Liga="LaLiga",
                EquipoUrl="osasuna.png",
                añoFundacion=1920,
                Jugadores = JugadoresBasicos(
                    "Sergio Herrera",
                    "David García",
                    "Aimar Oroz",
                    "Ante Budimir"
                )
            },

            new Equipo{
                NombreEquipo="Real Valladolid",
                Liga="LaLiga",
                EquipoUrl="valladolid.png",
                añoFundacion=1928,
                Jugadores = JugadoresBasicos(
                    "Jordi Masip",
                    "Javi Sánchez",
                    "Monchu",
                    "Shon Weissman"
                )
            }






        };
    }
    //Logica de los botones
    private void Premier_Clicked(object sender, EventArgs e)
    {
        FiltrarPorLiga("Premier League");
    }

    private void LaLiga_Clicked(object sender, EventArgs e)
    {
        FiltrarPorLiga("LaLiga");
    }


    private async void OnEquipoSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var equipoSeleccionado = e.CurrentSelection[0] as Equipo;

        if (equipoSeleccionado == null)
            return;

        collectionView.SelectedItem = null;

        await Navigation.PushAsync(new EquipoDetallePage(equipoSeleccionado));
    }
    public List<Jugador> JugadoresBasicos(
    string portero,
    string defensa,
    string medio,
    string delantero)
    {
        return new List<Jugador>
            {
                new Jugador { Nombre = portero, Posicion = "Portero", Dorsal = 1 },
                new Jugador { Nombre = defensa, Posicion = "Defensa", Dorsal = 4 },
                new Jugador { Nombre = medio, Posicion = "Centrocampista", Dorsal = 8 },
                new Jugador { Nombre = delantero, Posicion = "Delantero", Dorsal = 9 }
            };
    }




}