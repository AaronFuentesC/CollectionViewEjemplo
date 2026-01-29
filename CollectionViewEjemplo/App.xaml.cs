using CollectionViewEjemplo.Pages;

namespace CollectionViewEjemplo
{
    public partial class App : Application
    {
        public App(ServicioBDLocal servicioBDLocal)
        {
            InitializeComponent();


            Task.Run(async () =>
            {
                await servicioBDLocal.InicializarDatosAsync();
            });

            MainPage = new NavigationPage(
                new CollectionViewDemo(servicioBDLocal));
        }
    }


}