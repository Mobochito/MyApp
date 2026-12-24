using ApplicationLayer.Interfaces;
using Domain;

namespace ApplicationLayer.UseCases;

public sealed class DeletePeopleUseCase
{
    private readonly IDelete<PeopleEntity> _delete;

    public DeletePeopleUseCase(IDelete<PeopleEntity> delete)
    {
        _delete = delete ?? throw new ArgumentNullException(nameof(delete));
    }

    public Task Delete(Guid id)
    {
        return _delete.Delete(id);
    }
}
