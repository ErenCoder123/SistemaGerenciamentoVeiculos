using System.Text;
using System.Diagnostics;

namespace GerenciamentoVeiculos.Core.Infrastructure;

public static class ErrorLogger
{
    private static readonly string LogDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
    private static readonly string LogFilePath = Path.Combine(LogDirectory, "erros.log");

    public static void Log(string contexto, Exception ex)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);

            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine($"Data/Hora : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Contexto  : {contexto}");
            sb.AppendLine($"Tipo      : {ex.GetType().FullName}");
            sb.AppendLine($"Mensagem  : {ex.Message}");

            if (ex.InnerException is not null)
            {
                sb.AppendLine($"Interna   : {ex.InnerException.Message}");
            }

            sb.AppendLine("StackTrace:");
            sb.AppendLine(ex.StackTrace);
            sb.AppendLine();

            File.AppendAllText(LogFilePath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception logEx)
        {
            Debug.WriteLine($"Falha ao gravar arquivo de log: {logEx.Message}");
        }
    }
}