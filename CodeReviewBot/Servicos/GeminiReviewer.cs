namespace CodeReviewBot;

public class GeminiReviewer : IAiReviewer
{
    private string _apiKey;

    // O construtor pede a chave da API (vamos usar uma falsa por enquanto)
    public GeminiReviewer(string apiKey)
    {
        _apiKey = apiKey;
    }

    public string AnalisarCodigo(string nomeArquivo, string conteudoCodigo, string regrasMarkdown)
    {
        // 1. A mágica da IA acontece aqui: a Engenharia de Prompt!
        // É assim que "ensinamos" a IA o que ela deve fazer no momento da revisão.
        string prompt = $@"
Você é um revisor de código sênior rigoroso.
Revise o código abaixo baseando-se ESTRITAMENTE nas seguintes regras da empresa:

--- REGRAS ---
{regrasMarkdown}

--- CÓDIGO A SER REVISADO ---
{conteudoCodigo}

Aponte apenas as infrações. Se o código estiver perfeito, responda apenas 'Aprovado'.";

        Console.WriteLine($"\n[IA] Analisando o arquivo: {nomeArquivo}...");

        // 2. Aqui entra a requisição HTTP para o Google. 
        // Por enquanto, vamos simular que a IA encontrou um erro no try/catch para vermos o robô funcionar:

        string respostaSimuladaDaIA = $@"
Infrações encontradas no arquivo {nomeArquivo}:
- O bloco try/catch não está apenas lançando a exceção (throw). Verifique se há logs ou tratamentos indevidos conforme a regra de repositórios.";

        return respostaSimuladaDaIA;
    }
}