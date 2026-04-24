using GVP.Dominio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GVP.Infraestrutura.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly GVPContexto _gvpContexto;

        private DbSet<T> _dbSet;

        public Repository(GVPContexto gvpContexto)
        {
            _gvpContexto = gvpContexto;
            _dbSet = _gvpContexto.Set<T>();
        }

        public async Task<bool> Adicionar(T entity, CancellationToken cancellationToken = default)
        {
            try
            {

                await _gvpContexto.AddAsync(entity);

                return await _gvpContexto.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
        }

        public async Task<bool> Excluir(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await ObterPorId(id);

                if (entity is null) return false;

                _gvpContexto.Remove(entity);

                return await _gvpContexto.SaveChangesAsync(cancellationToken) > 0;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }
        public async Task<IEnumerable<T>> ObterTodos(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        public async Task<T?> ObterPorId(Guid id, CancellationToken cancellationToken = default)
        {
            return await _gvpContexto.Set<T>().FindAsync(id, cancellationToken);
        }

        public async Task<bool> Atualizar(T entity, CancellationToken cancellationToken = default)
        {
            try
            {
                _gvpContexto.Update(entity);

                return await _gvpContexto.SaveChangesAsync(cancellationToken) > 0;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }

        public async Task<bool> Existe(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(e => EF.Property<Guid>(e, "Id") == id, cancellationToken);
        }
    }
}
