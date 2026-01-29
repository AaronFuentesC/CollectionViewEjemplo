using System.Reflection;
using System.Text.Json;
using CollectionViewEjemplo.Models;


namespace CollectionViewEjemplo.Pages;


public partial class CollectionViewDemo : ContentPage
{
    private readonly ServicioBDLocal _db;
    private List<Equipo> _todosLosEquipos;

    public CollectionViewDemo(ServicioBDLocal db)
    {
        InitializeComponent();
        _db = db;

        CargarDatos(); 
        collectionView.ItemsSource = _todosLosEquipos;

    }

    // Metodo para filtrar por liga
    private void FiltrarPorLiga(string liga)
    {
        collectionView.ItemsSource = _todosLosEquipos
            .Where(e => e.Liga == liga)
            .ToList();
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
        if (e.CurrentSelection.Count == 0)
            return;

        var equipo = (Equipo)e.CurrentSelection[0];
        collectionView.SelectedItem = null;

        var equipoCompleto = await _db.ObtenerEquipoCompleto(equipo.id);

        await Navigation.PushAsync(new EquipoDetallePage(equipoCompleto));
    }



    /*
    private async void OnEquipoSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var equipoSeleccionado = e.CurrentSelection[0] as Equipo;

        if (equipoSeleccionado == null)
            return;

        collectionView.SelectedItem = null;

        await Navigation.PushAsync(new EquipoDetallePage(equipoSeleccionado));
    }*/
    /*
    private async Task<List<Equipo>> CargarEquiposDesdeJsonAsync()
    {
        using var stream = await FileSystem.OpenAppPackageFileAsync("data.json");
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();

        return JsonSerializer.Deserialize<List<Equipo>>(json);
    }*/
    /*
    private async void CargarDatos()
    {
        _todosLosEquipos = await CargarEquiposDesdeJsonAsync();
        collectionView.ItemsSource = _todosLosEquipos;
    }*/
    private async void CargarDatos()
    {
        _todosLosEquipos = await _db.ObtenerEquipos();
        collectionView.ItemsSource = _todosLosEquipos;
    }

}
