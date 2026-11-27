using System.Globalization;
using System.IO;
using System.Windows;
using ReservaUAB.Servicos;

namespace ReservaUAB;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var ptBr = new CultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentCulture = ptBr;
        CultureInfo.DefaultThreadCurrentUICulture = ptBr;

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show($"Ocorreu um erro inesperado:\n\n{args.Exception.Message}",
                "Reserva UAB", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        try
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "reservas.db");
            var backupDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ReservaLabUAB", "backups");
            new ServicoBackup(dbPath, backupDir, manter: 7).FazerBackup();
        }
        catch { }

        base.OnExit(e);
    }
}