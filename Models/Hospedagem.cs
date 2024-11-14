namespace MauiAppHotel.Models
{
    public class Hospedagem
    {
        public Quarto QuartoSelecionado { get; set; }

        public int QntAdulto { get; set; }

        public int QntCrianca { get; set; }

        public DateTime DataCheckIn { get; set; }

        public DateTime DataCheckOut { get; set; }

        public int Estadia
        {
            get => DataCheckOut.Subtract(DataCheckIn).Days;

        }

        public double ValorTotal 
        {
            get
            {
                double valor_adulto = QntAdulto * QuartoSelecionado.ValorDiariaAdulto;
                double valor_crianca = QntCrianca * QuartoSelecionado.ValorDiariaCrianca;

                double total = (valor_adulto + valor_crianca) * Estadia;
                return total;
            
            }
        }
    }
}
