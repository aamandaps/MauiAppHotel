using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    App PropriedadesApp;


    //lista de quartos
    public ContratacaoHospedagem()
	{
		InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        pck_quarto.ItemsSource = PropriedadesApp.lista_quartos;

        dtpck_checkin.MinimumDate = DateTime.Now;
      

	}

    //botão "sobre"
    private async void OnSobreButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Sobre());
    }
    
    //botão "avançar" para hospedagem contratada
    private async void Button_Clicked(object sender, EventArgs e)
    {

        try
        {
            Hospedagem h = new Hospedagem
            {
                QuartoSelecionado = (Quarto)pck_quarto.SelectedItem,
                QntAdulto = Convert.ToInt32(stp_adultos.Value),
                QntCrianca = Convert.ToInt32(stp_criancas.Value),
                DataCheckIn = dtpck_checkin.Date,
                DataCheckOut = dtpck_checkout.Date,
            };

            await Navigation.PushAsync(new HospedagemContratada()
            {
                BindingContext = h
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops!", ex.Message, "OK");
        }

    }

    //botão "detalhes dos quartos"
    private void Button_Clicked_1(object sender, EventArgs e)
    {

        try
        {
            Navigation.PushAsync(new DetalhesQuartos());
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops!", ex.Message, "OK");
        }

    }
}