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
                añoFundacion = 1878
            },

            new Equipo{
                NombreEquipo = "Newcastle United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/34.png",
                añoFundacion = 1892
            },

            new Equipo{
                NombreEquipo = "Bournemouth",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/35.png",
                añoFundacion = 1899
            },

            new Equipo{
                NombreEquipo = "Fulham",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/36.png",
                añoFundacion = 1879
            },

            new Equipo{
                NombreEquipo = "Wolverhampton Wanderers", 
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/39.png",
                añoFundacion = 1877
            },

            new Equipo{
                NombreEquipo = "Liverpool",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/40.png",
                añoFundacion = 1892
            },

            new Equipo{
                NombreEquipo = "Sunderland AFC",
                Liga = "Premier League",
                EquipoUrl = "https://r2.thesportsdb.com/images/media/team/badge/tprtus1448813498.png",
                añoFundacion = 1879
            },

            new Equipo{
                NombreEquipo = "Arsenal",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/42.png",
                añoFundacion = 1886
            },

            new Equipo{
                NombreEquipo = "Burnley",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/44.png",
                añoFundacion = 1882
            },

            new Equipo{
                NombreEquipo = "Everton",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/45.png",
                añoFundacion = 1878
            },

            new Equipo{
                NombreEquipo = "Tottenham Hotspur",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/47.png",
                añoFundacion = 1882
            },

            new Equipo{
                NombreEquipo = "West Ham United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/48.png",
                añoFundacion = 1895
            },

            new Equipo{
                NombreEquipo = "Chelsea",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/49.png",
                añoFundacion = 1905
            },

            new Equipo{
                NombreEquipo = "Manchester City",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/50.png",
                añoFundacion = 1880
            },

            new Equipo{
                NombreEquipo = "Brighton & Hove Albion",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/51.png",
                añoFundacion = 1901
            },

            new Equipo{
                NombreEquipo = "Crystal Palace",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/52.png",
                añoFundacion = 1905
            },

            new Equipo{
                NombreEquipo = "Brentford",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/55.png",
                añoFundacion = 1889
            },

            new Equipo{
                NombreEquipo = "Leeds United",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/63.png",
                añoFundacion = 1919
            },

            new Equipo{
                NombreEquipo = "Nottingham Forest",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/65.png",
                añoFundacion = 1865
            },

            new Equipo{
                NombreEquipo = "Aston Villa",
                Liga = "Premier League",
                EquipoUrl = "https://media.api-sports.io/football/teams/66.png",
                añoFundacion = 1874
            },
            //Equipos de LaLiga (imagenes locales)

            new Equipo{
                NombreEquipo="FC Barcelona",
                Liga="LaLiga",
                EquipoUrl="barcelona.png",
                añoFundacion=1899
            },
            new Equipo{
                NombreEquipo="Real Madrid",
                Liga="LaLiga",
                EquipoUrl="real_madrid.png",
                añoFundacion=1902
            },
            new Equipo{
                NombreEquipo="Atlético de Madrid",
                Liga="LaLiga",
                EquipoUrl="atletico.png",
                añoFundacion=1903
            },
            new Equipo{
                NombreEquipo="Sevilla FC",
                Liga="LaLiga",
                EquipoUrl="sevilla.png",
                añoFundacion=1890
            },
            new Equipo{
                NombreEquipo="Valencia CF",
                Liga="LaLiga",
                EquipoUrl="valencia.png",
                añoFundacion=1919
            },
            new Equipo{
                NombreEquipo="Athletic Club",
                Liga="LaLiga",
                EquipoUrl="athletic_club.png",
                añoFundacion=1898
            },
            new Equipo{
                NombreEquipo="Real Sociedad",
                Liga="LaLiga",
                EquipoUrl="real_sociedad.png",
                añoFundacion=1909
            },
            new Equipo{
                NombreEquipo="Villarreal CF",
                Liga="LaLiga",
                EquipoUrl="villarreal.png",
                añoFundacion=1923
            },
            new Equipo{
                NombreEquipo="Real Betis",
                Liga="LaLiga",
                EquipoUrl="betis.png",
                añoFundacion=1907
            },
            new Equipo{
                NombreEquipo="Celta de Vigo",
                Liga="LaLiga",
                EquipoUrl="celta.png",
                añoFundacion=1923
            },
            new Equipo{
                NombreEquipo="Getafe CF",
                Liga="LaLiga",
                EquipoUrl="getafe.png",
                añoFundacion=1983
            },
            new Equipo{
                NombreEquipo="Girona FC",
                Liga="LaLiga",
                EquipoUrl="girona.png",
                añoFundacion=1930
            },
            new Equipo{
                NombreEquipo="Rayo Vallecano",
                Liga="LaLiga",
                EquipoUrl="rayo_vallecano.png",
                añoFundacion=1924
            },
            new Equipo{
                NombreEquipo="Deportivo Alavés",
                Liga="LaLiga",
                EquipoUrl="alaves.png",
                añoFundacion=1921
            },
            new Equipo{
                NombreEquipo="Espanyol",
                Liga="LaLiga",
                EquipoUrl="espanyol.png",
                añoFundacion=1900
            },
            new Equipo{
                NombreEquipo="Elche CF",
                Liga="LaLiga",
                EquipoUrl="elche.png",
                añoFundacion=1923
            },
            new Equipo{
                NombreEquipo="Levante UD",
                Liga="LaLiga",
                EquipoUrl="levante.png",
                añoFundacion=1909
            },
            new Equipo{
                NombreEquipo="RCD Mallorca",
                Liga="LaLiga",
                EquipoUrl="mallorca.png",
                añoFundacion=1916
            },
            new Equipo{
                NombreEquipo="CA Osasuna",
                Liga="LaLiga",
                EquipoUrl="osasuna.png",
                añoFundacion=1920
            },
            new Equipo{
                NombreEquipo="Real Valladolid",
                Liga="LaLiga",
                EquipoUrl="valladolid.png",
                añoFundacion=1928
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

}