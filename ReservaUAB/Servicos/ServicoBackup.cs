using System.IO;

namespace ReservaUAB.Servicos;

public class ServicoBackup
{
    private readonly string _caminhoDb;
    private readonly string _pastaBackup;
    private readonly int _manter;

    public ServicoBackup(string caminhoDb, string pastaBackup, int manter = 7)
    {
        _caminhoDb = caminhoDb;
        _pastaBackup = pastaBackup;
        _manter = manter;
    }

    public void FazerBackup()
    {
        try
        {
            if (!File.Exists(_caminhoDb)) return;
            Directory.CreateDirectory(_pastaBackup);
            var nome = $"reservas_{DateTime.Now:yyyyMMdd_HHmmss}.db";
            File.Copy(_caminhoDb, Path.Combine(_pastaBackup, nome), overwrite: true);

            var arquivos = new DirectoryInfo(_pastaBackup)
                .GetFiles("reservas_*.db")
                .OrderByDescending(f => f.CreationTime)
                .ToList();
            foreach (var antigo in arquivos.Skip(_manter))
                antigo.Delete();
        }
        catch { }
    }
}