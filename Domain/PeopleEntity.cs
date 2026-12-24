namespace Domain;

public sealed class PeopleEntity
{
    public Guid Id { get; }
    public string Name { get; }
    public DateTime Birthdate { get; }

    public PeopleEntity(string name, DateTime birthdate)
        : this(Guid.NewGuid(), name, birthdate)
    {
    }

    public static PeopleEntity Rehydrate(Guid id, string name, DateTime birthdate)
    {
        return new PeopleEntity(id, name, birthdate);
    }

    private PeopleEntity(Guid id, string name, DateTime birthdate)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        if (birthdate == default)
        {
            throw new ArgumentException("Birthdate is required.", nameof(birthdate));
        }

        Id = id;
        Name = name;
        Birthdate = birthdate;
    }
}
