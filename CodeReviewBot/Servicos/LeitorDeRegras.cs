namespace CodeReviewBot;

public class RuleReader
{
    public string LerRegras(string caminho)
    {
        try
        {
            if (File.Exists(caminho))
            {
                return File.ReadAllText(caminho);
            }
            Console.WriteLine("Arquivo markdown de regras não encontrado.");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao ler regras: {ex.Message}");
            return null;
        }
    }
}
