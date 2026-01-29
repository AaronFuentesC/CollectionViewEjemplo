namespace CollectionViewEjemplo
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private readonly ServicioBDLocal servicioBDLocal;


        public MainPage(ServicioBDLocal servicioBDLocal)
        {
            InitializeComponent();
            this.servicioBDLocal = servicioBDLocal;
            Task.Run(async () =>
            {
                // Ejemplo de uso del servicio de base de datos local
                var equipos = await this.servicioBDLocal.ObtenerEquipos();
                // Aquí puedes hacer algo con la lista de equipos obtenida
            });
        }


        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }

}
