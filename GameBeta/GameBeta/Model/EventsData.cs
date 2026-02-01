namespace GameBeta.Model;

public interface IEventData
{
    ClientEvent ToClientEvent();
}

public record ErrorData(int playerId, string error) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new ErrorEvent { Data = this };
}

public record PlayerMovedData(int playerId, int fromX, int fromY, int toX, int toY) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new PlayerMovedEvent { Data = this };
}

public record EnemyMovedData(int enemyId, int fromX, int fromY, int toX, int toY) : IEventData
{
    public ClientEvent ToClientEvent()
        => new EnemyMovedEvent { Data = this };
}

public record ItemPickedUpData(int playerId, int itemId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new ItemPickedUpEvent { Data = this };
}

public record ItemDroppedData(int playerId, int itemId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new ItemDroppedEvent { Data = this };
}

public record ItemDroppedAllData(int playerId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new ItemDroppedAllEvent { Data = this };
}

public record PotionDrankData(int playerId, int potionId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new PotionDrankEvent { Data = this };
}

public record ItemEquippedData(int playerId, int itemId, char hand) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new ItemEquippedEvent { Data = this };
}

public record ClearHandsData(int playerId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new ClearHandsEvent { Data = this };
}

public record StartAttackData(int playerId, int enemyId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new StartAttackEvent { Data = this };
}

public record EnemyAttackData(int playerId, int enemyId, int damage) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new EnemyAttackEvent { Data = this };
}

public record PlayerAttackData(int playerId, int enemyId, int damage) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new PlayerAttackEvent { Data = this };
}

public record EnemyDiedData(int enemyId, int playerId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new EnemyDiedEvent { Data = this };
}

public record PlayerDiedData(int playerId, int enemyId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new PlayerDiedEvent { Data = this };
}

public record PotionDurationUpdate(int playerId) : IEventData
{
    public ClientEvent ToClientEvent() 
        => new PotionDurationUpdateEvent { Data = this };
}