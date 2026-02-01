using System.Text.Json.Serialization;

namespace GameBeta.Model;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(PlayerMovedEvent), "playerMoved")]
[JsonDerivedType(typeof(ItemPickedUpEvent), "pickUp")]
[JsonDerivedType(typeof(ItemDroppedEvent), "itemDrop")]
[JsonDerivedType(typeof(ItemDroppedAllEvent), "itemDropAll")]
[JsonDerivedType(typeof(PotionDrankEvent), "drinkPotion")]
[JsonDerivedType(typeof(ItemEquippedEvent), "equip")]
[JsonDerivedType(typeof(ClearHandsEvent), "clearHands")]
[JsonDerivedType(typeof(StartAttackEvent), "startAttack")]
[JsonDerivedType(typeof(EnemyAttackEvent), "enemyAttack")]
[JsonDerivedType(typeof(PlayerAttackEvent), "playerAttack")]
[JsonDerivedType(typeof(EnemyDiedEvent), "enemyDied")]
[JsonDerivedType(typeof(PlayerDiedEvent), "playerDied")]
[JsonDerivedType(typeof(PotionDurationUpdateEvent), "potionDurationUpdate")]
[JsonDerivedType(typeof(EnemyMovedEvent), "enemyMoved")]
public abstract class ClientEvent
{
    public abstract void ApplyTo(ClientModel model);
}

public class ErrorEvent : ClientEvent
{
    public ErrorData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleError(Data);
}
public class PlayerMovedEvent : ClientEvent
{
    public PlayerMovedData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandlePlayerMoved(Data);
}

public class EnemyMovedEvent : ClientEvent
{
    public EnemyMovedData Data { get; init; }

    public override void ApplyTo(ClientModel model)
        => model.HandleEnemyMoved(Data);
}

public class ItemPickedUpEvent : ClientEvent
{
    public ItemPickedUpData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleItemPickedUp(Data);
}

public class ItemDroppedEvent : ClientEvent
{
    public ItemDroppedData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleItemDropped(Data);
}

public class ItemDroppedAllEvent : ClientEvent
{
    public ItemDroppedAllData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleItemDroppedAll(Data);
}

public class PotionDrankEvent : ClientEvent
{
    public PotionDrankData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandlePotionDrank(Data);
}

public class ItemEquippedEvent : ClientEvent
{
    public ItemEquippedData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleItemEquipped(Data);
}

public class ClearHandsEvent : ClientEvent
{
    public ClearHandsData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleClearHands(Data);
}

public class StartAttackEvent : ClientEvent
{
    public StartAttackData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleStartAttack(Data);
}

public class EnemyAttackEvent : ClientEvent
{
    public EnemyAttackData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleEnemyAttack(Data);
}

public class PlayerAttackEvent : ClientEvent
{
    public PlayerAttackData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandlePlayerAttack(Data);
}

public class EnemyDiedEvent : ClientEvent
{
    public EnemyDiedData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandleEnemyDied(Data);
}

public class PlayerDiedEvent : ClientEvent
{
    public PlayerDiedData Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandlePlayerDied(Data);
}

public class PotionDurationUpdateEvent : ClientEvent
{
    public PotionDurationUpdate Data { get; init; }
    public override void ApplyTo(ClientModel model) 
        => model.HandlePotionDurationUpdate(Data);
}
