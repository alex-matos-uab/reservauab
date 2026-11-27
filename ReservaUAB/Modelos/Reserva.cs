namespace ReservaUAB.Modelos;

public class Reserva
{
    public long Id { get; set; }
    public string Data { get; set; } = "";
    public int Turno { get; set; }
    public string Nome { get; set; } = "";
    public string Finalidade { get; set; } = "";
    public string Atendente { get; set; } = "";
    public string? GrupoId { get; set; }
    public bool Recorrente { get; set; }
    public string CriadoEm { get; set; } = "";
}