namespace GameBeta.Model;

public static class DeltaGenerator
{
    public static UpdateDto CreateDelta(IEnumerable<IEventData> domainEvents)
        => new()
        {
            updates = domainEvents
                .Select(de => de.ToClientEvent())
                .ToList()
        };
}