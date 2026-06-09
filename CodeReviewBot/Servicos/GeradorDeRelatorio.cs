namespace CodeReviewBot.Servicos;

public class GeradorDeRelatorio
{
    public void Salvar(string caminhoDoArquivoRevisado, string respostaIA)
    {
        try
        {
            string caminhoRelatorio = caminhoDoArquivoRevisado + ".review.txt";
            File.WriteAllText(caminhoRelatorio, respostaIA);
            Console.WriteLine($"[Sucesso] Relatório gerado em: {caminhoRelatorio}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao gerar relatório txt: {ex.Message}");
        }
    }
}