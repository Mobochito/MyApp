namespace ApplicationLayer.Interfaces;

public interface IAdd<T>
{
    Task Add(T entity);
}
