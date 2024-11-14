using MauiAppHotel.Models;

namespace MauiAppHotel
{
    public partial class App : Application
    {
        public List<Quarto> lista_quartos = new List<Quarto>
        {
            new Quarto
            {
                Descricao = "Suíte Master Deluxe ",

                ValorDiariaAdulto = 3037, ValorDiariaCrianca = 2150
            },

             new Quarto
             {
                Descricao = "Suíte Master",

                ValorDiariaAdulto = 1540 , ValorDiariaCrianca = 1020
             },

              new Quarto
              {
                 Descricao = "Suíte Standard",

                 ValorDiariaAdulto = 890 , ValorDiariaCrianca = 511
              },

               new Quarto
               {
                  Descricao = "Suíte Twin Deluxe",

                  ValorDiariaAdulto = 3390 , ValorDiariaCrianca = 2210
               },

                new Quarto
                {
                   Descricao = "Suíte Twin Simples",

                   ValorDiariaAdulto = 1170 , ValorDiariaCrianca = 610
                }

        };
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.ContratacaoHospedagem());
        }

        protected override  Window CreateWindow (IActivationState? activationState)
        {
            var window = base.CreateWindow (activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }


    }
}
