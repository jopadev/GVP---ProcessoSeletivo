namespace GVP.Dominio.Interfaces.Services
{
    public interface IServiceBase<T> where T : class
    {
        Task<bool> Adicionar(T entity);
        Task<bool> Excluir(Guid id);
        Task<bool> Atualizar(T entity);
        Task<T?> ObterPorId(Guid id);
        Task<IEnumerable<T>> ObterTodos();
        Task<bool> Existe(Guid id);
    }
}
