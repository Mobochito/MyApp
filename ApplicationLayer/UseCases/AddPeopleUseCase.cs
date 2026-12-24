using ApplicationLayer.Interfaces;
using Domain;

namespace ApplicationLayer.UseCases;

public sealed class AddPeopleUseCase
{
    private readonly IAdd<PeopleEntity> _add;

    public AddPeopleUseCase(IAdd<PeopleEntity> add)
    {
        _add = add ?? throw new ArgumentNullException(nameof(add));
    }

    public Task Add(PeopleEntity people)
    {
        return _add.Add(people);
    }
}
