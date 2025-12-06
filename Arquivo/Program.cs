using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string origem = @"C:\Users\Dev\Downloads";
        string destino = @"C:\Users\Dev\Documents";
        string caminhoLog = @"C:\Users\Dev\source\repos\ArquivoPasta\Arquivo\log_movimentos.txt";
        int maximo = 100;  
        int contador = 0;

        // Garante que o diretório de destino existe
        Directory.CreateDirectory(destino);

        // Lista arquivos da origem
        string[] arquivosOrigem = Directory.GetFiles(origem);

        // Abre o arquivo de log
        using (StreamWriter log = new StreamWriter(caminhoLog, true, System.Text.Encoding.UTF8))
        {
            log.WriteLine("Log de movimentação de arquivos");
            log.WriteLine("=================================");
            log.WriteLine();

            foreach (string caminhoArquivoOrigem in arquivosOrigem)
            {
                
                if (contador >= maximo)
                    break;

                string nomeArquivo = Path.GetFileName(caminhoArquivoOrigem);

                // Verifica se o arquivo tem extensão .png ou .jpg
                if (nomeArquivo.EndsWith(".tiff", StringComparison.OrdinalIgnoreCase) ||
                    nomeArquivo.EndsWith(".tif", StringComparison.OrdinalIgnoreCase))
                {
                    string caminhoArquivoDestino = Path.Combine(destino, nomeArquivo);

                    try
                    {
                        // Move o arquivo
                        File.Move(caminhoArquivoOrigem, caminhoArquivoDestino);
                        string resultado = $"Movido: {nomeArquivo}";

                        // Registra a movimentação no log
                        log.WriteLine(resultado);
                        log.WriteLine($"Origem: {caminhoArquivoOrigem}");
                        log.WriteLine($"Destino: {caminhoArquivoDestino}");
                        log.WriteLine();

                        contador++;
                    }
                    catch (Exception e)
                    {
                        log.WriteLine($"Erro ao mover {nomeArquivo}: {e.Message}");
                        log.WriteLine();
                    }
                }
            }
        }

        Console.WriteLine("Movimentação concluída. Verifique o log para mais detalhes.");
    }
}
