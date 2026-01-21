using CollectionViewEjemplo.Models;

namespace CollectionViewEjemplo.Pages;

public partial class EquipoDetallePage : ContentPage
{
    public EquipoDetallePage(Equipo equipo)
    {
        InitializeComponent();
        BindingContext = equipo;
    }
}
