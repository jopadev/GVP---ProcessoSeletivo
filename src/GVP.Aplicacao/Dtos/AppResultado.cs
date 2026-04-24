
namespace GVP.Aplicacao.Dtos
{
    public class AppResultado<T>
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
        public T Dados { get; set; }
        public IEnumerable<string> Erros { get; set; }

        public static AppResultado<T> Ok(T dados, string mensagem = null)
        {
            return new AppResultado<T>
            {
                Sucesso = true,
                Mensagem = mensagem,
                Dados = dados
            };
        }

        public static AppResultado<T> Falha(string mensagem, IEnumerable<string> erros = null)
        {
            return new AppResultado<T>
            {
                Sucesso = false,
                Mensagem = mensagem,
                Erros = erros
            };
        }
    }
}
