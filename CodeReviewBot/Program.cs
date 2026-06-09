namespace CodeReviewBot;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Iniciando Code Review Bot...");

        string caminhoDiretorio = @"C:\testeBot";
        string caminhoRegras = Path.Combine(caminhoDiretorio, "Regras.md");

        RuleReader ruleReader = new RuleReader();
        string regras = ruleReader.LerRegras(caminhoRegras);

        if (string.IsNullOrEmpty(regras))
        {
            Console.WriteLine("Processo abortado: Regras não encontradas.");
            return;
        }

        Console.WriteLine("Iniciando varredura de arquivos...");

        FileScanner scanner = new FileScanner();
        List<string> arquivosParaRevisar = scanner.MapearArquivos(caminhoDiretorio);

        Console.WriteLine($"Foram encontrados {arquivosParaRevisar.Count} arquivos para revisão.");
        Console.WriteLine("Iniciando processo de revisão...");

        IAiReviewer reviewer = new GeminiReviewer("MINHA_CHAVE_FALSA_123");
        ReportGenerator reportGenerator = new ReportGenerator();

        foreach (var caminhoArquivo in arquivosParaRevisar)
        {
            // 1. Lê o conteúdo do código que será revisado
            string conteudoCodigo = File.ReadAllText(caminhoArquivo);

            // 2. Manda para a IA (passando o nome, o código e as regras em Markdown)
            string resultadoRevisao = reviewer.AnalisarCodigo(caminhoArquivo, conteudoCodigo, regras);

            // 3. Salva a resposta em um arquivo .txt
            reportGenerator.SalvarRelatorio(caminhoArquivo, resultadoRevisao);
        }

        Console.WriteLine("\nRevisão concluída com sucesso!");
    }
}