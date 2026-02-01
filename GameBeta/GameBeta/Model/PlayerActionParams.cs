using System.Text.Json.Serialization;

namespace GameBeta.Model;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "actionType")]
[JsonDerivedType(typeof(MoveAction), "move")]
[JsonDerivedType(typeof(PickUpAction), "pickUp")]
[JsonDerivedType(typeof(DropItemAction), "itemDrop")]
[JsonDerivedType(typeof(DropAllItemsAction), "itemDropAll")]
[JsonDerivedType(typeof(EquipAction), "equip")]
[JsonDerivedType(typeof(ClearHandsAction), "clearHands")]
[JsonDerivedType(typeof(DrinkPotionAction), "drinkPotion")]
[JsonDerivedType(typeof(StartAttackAction), "startAttack")]
[JsonDerivedType(typeof(AttackAction), "attack")]
[JsonDerivedType(typeof(PlayerDiedAction), "playerDied")]
[JsonDerivedType(typeof(QuitAction), "quit")]
public abstract class PlayerAction
{
    public int playerId { get; set; }
    public abstract IEnumerable<IEventData> Execute(GameModel model);
}

public class MoveAction : PlayerAction
{
    public Direction direction { get; set; }

    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.MovePlayer(playerId, direction);
}

public class PickUpAction : PlayerAction
{
    public int itemId { get; set; }
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.PickUpItem(playerId, itemId);
}

public class DropItemAction : PlayerAction
{
    public int itemId { get; set; }
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.DropItem(playerId, itemId);
}

public class DropAllItemsAction : PlayerAction
{
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.DropAllItems(playerId);
}

public class EquipAction : PlayerAction
{
    public int itemId { get; set; }
    public char hand  { get; set; }
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.EquipItem(playerId, itemId, hand);
}

public class ClearHandsAction : PlayerAction
{
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.ClearHands(playerId);
}

public class DrinkPotionAction : PlayerAction
{
    public int potionId { get; set; }
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.DrinkPotion(playerId, potionId);
}

public class StartAttackAction : PlayerAction
{
    public int enemyId { get; set; }
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.StartAttack(playerId, enemyId);
}

public class AttackAction : PlayerAction
{
    public int enemyId    { get; set; }
    public int attackType { get; set; }
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.Attack(playerId, enemyId, attackType);
}

public class PlayerDiedAction : PlayerAction
{
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.KillPlayer(playerId);
}

public class QuitAction : PlayerAction
{
    public override IEnumerable<IEventData> Execute(GameModel model)
        => model.KillPlayer(playerId);
}