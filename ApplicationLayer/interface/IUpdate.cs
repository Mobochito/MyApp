namespace ApplicationLayer.Interfaces;

public interface IUpdate<T>
{
    Task Update(T entity);
}
