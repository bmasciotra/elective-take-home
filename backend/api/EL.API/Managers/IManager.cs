namespace api.Managers;

public interface IManager<T>
{
    Task<T> Create(T entity);
    Task<T> Update(T entity);
    Task<T> Delete(T entity);
    Task<T> Get(Guid id);
    Task<IList<T>> GetAll();
}
