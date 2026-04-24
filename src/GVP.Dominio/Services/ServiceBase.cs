using GVP.Dominio.Interfaces.Repositories;
using GVP.Dominio.Interfaces.Services;

namespace GVP.Dominio.Services
{
    public class ServiceBase<T> : IServiceBase<T> where T : class
    {
        private readonly IRepository<T> _repository;

        public ServiceBase(IRepository<T> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Adicionar(T entity)
        {
            return await _repository.Adicionar(entity);
        }

        public async Task<bool> Excluir(Guid id)
        {
            return await _repository.Excluir(id);
        }

        public async Task<IEnumerable<T>> ObterTodos()
        {
            return await _repository.ObterTodos();
        }

        public async Task<T?> ObterPorId(Guid id)
        {
            return await _repository.ObterPorId(id);
        }

        public async Task<bool> Atualizar(T entity)
        {
            return await _repository.Atualizar(entity);
        }

        public async Task<bool> Existe(Guid id)
        {
            return await _repository.Existe(id);
        }
    }
}
