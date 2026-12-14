using GerenciamentoVeiculos.Core.Data;
using GerenciamentoVeiculos.Core.Infrastructure;
using GerenciamentoVeiculos.Core.Services;
using GerenciamentoVeiculos.UI.Forms;

namespace GerenciamentoVeiculos.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) =>
        {
            ErrorLogger.Log("Application.ThreadException", args.Exception);
            MessageBox.Show(
                "Ocorreu um erro inesperado na aplicação. Os detalhes foram salvos no arquivo de log.",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
            {
                ErrorLogger.Log("AppDomain.UnhandledException", ex);
            }
        };

        var connectionFactory = new DbConnectionFactory();
        var marcaService = new MarcaService(new MarcaRepository(connectionFactory));
        var veiculoService = new VeiculoService(new VeiculoRepository(connectionFactory));

        Application.Run(new FrmPrincipal(marcaService, veiculoService));
    }
}