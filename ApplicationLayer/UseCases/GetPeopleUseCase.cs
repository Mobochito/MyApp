using ApplicationLayer.Interfaces;
using Domain;

namespace ApplicationLayer.UseCases;

public sealed class GetPeopleUseCase
{
    private readonly IGet<PeopleEntity> _get;

    public GetPeopleUseCase(IGet<PeopleEntity> get)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
    }

    public Task<IEnumerable<PeopleEntity>> Get()
    {
        return _get.Get();
    }

    public Task<PeopleEntity?> GetById(Guid id)
    {
        return _get.GetById(id);
    }
}
