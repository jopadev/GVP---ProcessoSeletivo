namespace GVP.Dominio.Interfaces.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<bool> Adicionar(T entity, CancellationToken cancellationToken = default);
        Task<bool> Excluir(Guid id, CancellationToken cancellationToken = default);
        Task<bool> Atualizar(T entity, CancellationToken cancellationToken = default);
        Task<T?> ObterPorId(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<T>> ObterTodos(CancellationToken cancellationToken = default);
        Task<bool> Existe(Guid id, CancellationToken cancellationToken = default);
    }
}
