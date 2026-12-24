namespace ApplicationLayer.Interfaces;

public interface IDelete<T>
{
    Task Delete(Guid id);
}
