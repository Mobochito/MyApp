using ApplicationLayer.Interfaces;
using Domain;

namespace ApplicationLayer.UseCases;

public sealed class UpdatePeopleUseCase
{
    private readonly IUpdate<PeopleEntity> _update;

    public UpdatePeopleUseCase(IUpdate<PeopleEntity> update)
    {
        _update = update ?? throw new ArgumentNullException(nameof(update));
    }

    public Task Update(PeopleEntity people)
    {
        return _update.Update(people);
    }
}
