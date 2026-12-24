namespace ApplicationLayer.Interfaces;

public interface IGet<T>
{
    Task<IEnumerable<T>> Get();
    Task<T?> GetById(Guid id);
}
