namespace CodeReviewBot.Servicos;

public class BuscadorDeArquivos
{
    public List<string> Buscar(string diretorioBase)
    {
        var arquivosEncontrados = new List<string>();
        try
        {
            string[] extensoes = { "*.cs", "*.txt", "*.md" };

            foreach (var ext in extensoes)
            {
                arquivosEncontrados.AddRange(Directory.GetFiles(diretorioBase, ext, SearchOption.AllDirectories));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar arquivos: {ex.Message}");
        }
        return arquivosEncontrados;
    }
}