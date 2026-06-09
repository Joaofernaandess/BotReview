namespace CodeReviewBot
{
    public interface IAiReviewer
    {
        // Este é o contrato: Qualquer IA que formos usar no futuro 
        // OBRIGATORIAMENTE terá que saber executar este método.
        string AnalisarCodigo(string nomeArquivo, string conteudoCodigo, string regrasMarkdown);
    }
}