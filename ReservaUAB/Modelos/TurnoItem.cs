using System.Windows;

namespace ReservaUAB.Modelos;

public class TurnoItem
{
    public int Numero { get; init; }
    public string NomeTurno { get; init; } = "";
    public Reserva? Reserva { get; init; }
    public bool Encerrado { get; init; }

    public string Estado => Reserva != null ? "Reservado" : Encerrado ? "Encerrado" : "Livre";

    public string Detalhe
    {
        get
        {
            if (Reserva != null)
            {
                var texto = Reserva.Nome;
                if (!string.IsNullOrWhiteSpace(Reserva.Finalidade)) texto += $"\n{Reserva.Finalidade}";
                if (!string.IsNullOrWhiteSpace(Reserva.Atendente)) texto += $"\nAtendente: {Reserva.Atendente}";
                if (Reserva.Recorrente) texto += "\n(Reserva recorrente)";
                return texto;
            }
            return Encerrado ? "Turno já encerrado." : "Disponível para reserva.";
        }
    }

    public string CorFundo => Reserva != null ? "#FDECEA" : Encerrado ? "#F0F0F0" : "#E8F5E9";
    public string CorBorda => Reserva != null ? "#E53935" : Encerrado ? "#9E9E9E" : "#43A047";
    public Visibility VisibilidadeDica => Reserva == null && !Encerrado ? Visibility.Visible : Visibility.Collapsed;
}