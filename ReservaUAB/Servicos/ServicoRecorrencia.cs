namespace ReservaUAB.Servicos;

public class ServicoRecorrencia
{
    public DateTime? FimSemestre(DateTime data)
    {
        var ano = data.Year;
        var junho = new DateTime(ano, 6, 30);
        var dezembro = new DateTime(ano, 12, 15);
        if (data <= junho) return junho;
        if (data <= dezembro) return dezembro;
        return new DateTime(ano + 1, 6, 30);
    }

    public List<DateTime> CalcularDatas(DateTime inicio, int totalSemanas)
    {
        var fim = FimSemestre(inicio);
        var datas = new List<DateTime>();
        var cursor = inicio.Date;
        while (datas.Count < totalSemanas && cursor <= fim.Value)
        {
            datas.Add(cursor);
            cursor = cursor.AddDays(7);
        }
        return datas;
    }
}