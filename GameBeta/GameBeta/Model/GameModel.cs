using GameBeta.Model.Entities;
using GameBeta.Model.Events;
using GameBeta.Model.Fighting;
using GameBeta.Model.Generation;
using GameBeta.Model.Items;
using GameBeta.Model.Items.Potions;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model;

public enum Direction { Up, Down, Left, Right }


public class GameModel
{
    private Map map { get; set; } = new Map();
    private Dictionary<int, Player> players { get; set; } = new();
    private Dictionary<int, IEnemy> enemies { get; set; } = new();
    private Dictionary<int, EventManager> eventManagers { get; set; } = new();

    public IReadOnlyDictionary<int, Player> Players => players;
    public IReadOnlyDictionary<int, IEnemy> Enemies => enemies;
    public Map Map => map;
    
    public int AddPlayer()
    {
        int newId = players.Count;
        (int startX, int startY) = (1, 1); 
        
        EventManager manager = new();
        eventManagers.Add(newId, manager);
        Player player = new Player((startX, startY), manager);
        players.Add(newId, player);
        return newId;
    }

    public void InitializeWorld(DungeonDirector director, int startX = 1, int startY = 1)
    {
        var builder = new MapBuilder(Map, startX, startY);
        director.BuildFullMap(builder);
        
        for (int y = 0; y < Map.Height; y++)
        {
            for (int x = 0; x < Map.Width; x++)
            {
                var tile = Map.GetTile(x, y);
                var enemy = tile.GetEnemy();
                if (enemy != null)
                    RegisterEnemy(enemy);
            }
        }
    }
    
    private void RegisterEnemy(IEnemy enemy)
    {
        enemies[((EnemyBase)enemy).GetId()] = enemy;
    }
    
    public IReadOnlyList<IEventData> MovePlayer(int playerId, Direction dir)
    {
        Player player = players[playerId];
        (int oldX, int oldY) = (player.GetX(), player.GetY());
        (int newX, int newY) = dir switch
        {
            Direction.Up => (oldX, oldY - 1),
            Direction.Down => (oldX, oldY + 1),
            Direction.Left => (oldX - 1, oldY),
            Direction.Right => (oldX + 1, oldY),
            _ => throw new ArgumentOutOfRangeException(nameof(dir), dir, null)
        };
        
        if (!map.CheckWithinBounds(newX, newY) || !map.GetTile(newX, newY).IsWalkable())
            return [new ErrorData(playerId, "Invalid move")];

        player.MoveTo(newX, newY);
        player.TickPotions();
        
        if (map.IsEnemyNearbyTile(newX, newY))
        {
            var nearby = map.GetTile(newX, newY).GetNearbyEnemy()!;
            player.SetNearbyEnemy(nearby);
        }
        else
        {
            player.SetNearbyEnemy(null);
        }
        
        return [
            new PlayerMovedData(playerId, oldX, oldY, newX, newY),
            new PotionDurationUpdate(playerId) 
        ];
    }
    
    public IReadOnlyList<IEventData> PickUpItem(int playerId, int itemId)
    {
        Player player = players[playerId];
        Tile tile = map.GetTile(player.GetX(), player.GetY());
        IItem? item = tile.GetTileItems().FirstOrDefault(i => i.GetId() == itemId);
        if (item == null)
        {
            return [new ErrorData(playerId, "Item not found")];
        }

        int itemIndex = tile.GetTileItems().IndexOf(item);
        player.PickUpItem(item);
        map.RemoveItemAt(player.GetX(), player.GetY(), itemIndex);
        return [new ItemPickedUpData(playerId, itemId)];
    }

    public IReadOnlyList<IEventData> DropItem(int playerId, int itemId)
    {
        Player player = players[playerId];
        var playerInventory = player.GetEquipment().GetInventory();
        
        bool itemExists = playerInventory.Any(x => x.GetId() == itemId);
        if (!itemExists)
            return [new ErrorData(playerId, "Item does not exist")];
        
        var item = playerInventory.FirstOrDefault(x => x.GetId() == itemId)!;
        int itemIndex = playerInventory.IndexOf(item);
        player.DropItem(itemIndex);
        map.AddItemToTile(player.GetX(), player.GetY(), item);
        
        return [new ItemDroppedData(playerId, itemId)];
    }

    public IReadOnlyList<IEventData> DropAllItems(int playerId)
    {
        Player player = players[playerId];
        var items = player.GetEquipment().GetInventory();
        while (items.Count > 0)
        {
            IItem item = player.DropItem(0);
            map.AddItemToTile(player.GetX(), player.GetY(), item);
        }
        
        return [new ItemDroppedAllData(playerId)];
    }

    public IReadOnlyList<IEventData> EquipItem(int playerId, int itemId, char hand)
    {
        Player player = players[playerId];
        var itemList = player.GetEquipment().GetInventory();
        
        bool itemExists = itemList.Any(x => x.GetId() == itemId);
        if (!itemExists)
            return [new ErrorData(playerId, "Item does not exist")];
        
        int itemIndex = itemList.IndexOf(itemList.First(x => x.GetId() == itemId));
        player.EquipItem(hand, itemIndex);
        
        return [new ItemEquippedData(playerId, itemId, hand)];
    }

    public IReadOnlyList<IEventData> ClearHands(int playerId)
    {
        Player player = players[playerId];
        player.ClearHands();
        return [new ClearHandsData(playerId)];
    }

    public IReadOnlyList<IEventData> DrinkPotion(int playerId, int potionId)
    {
        Player player = players[playerId];

        if (!player.PotionAvailable(potionId))
            return [new ErrorData(playerId, "Potion does not exist")];
        
        List<PotionBase> availablePotions = player.GetEquipment().GetAvailablePotions();
        int potionIndex = availablePotions.IndexOf(availablePotions.First(x => x.GetId() == potionId));
        
        player.UsePotion(potionIndex);
        return [new PotionDrankData(playerId, potionId)];
    }

    public IReadOnlyList<IEventData> StartAttack(int playerId, int enemyId)
    {
        Player player = players[playerId];
        IEnemy enemy = enemies[enemyId];
        if (enemy != player.GetNearbyEnemy())
            return [new ErrorData(playerId, "Invalid enemy")];
        
        player.SetInCombat(true); 
        return [new StartAttackData(playerId, enemyId)];
    }

    public IReadOnlyList<IEventData> Attack(int playerId, int enemyId, int attackType)
    {
        Player player = players[playerId];
        if(!enemies.TryGetValue(enemyId, out var enemy))
            return [new ErrorData(playerId, "Invalid enemy")];
        
        BattleSystem battle = new BattleSystem(player, enemy);
        List<IEventData> result = [];
        
        CombatResult cr = battle.AttackEnemy(attackType);
        
        enemy.DecreaseHealth(cr.damageToEnemy); 
        if (!cr.enemyDied)
        {
            player.DecreaseHealth(cr.damageToPlayer);
        }

        PlayerAttackData playerAttack = new PlayerAttackData(playerId, enemyId, cr.damageToEnemy);
        EnemyAttackData enemyAttack = new EnemyAttackData(playerId, enemyId, cr.damageToPlayer);
        
        result.Add(playerAttack);
        result.Add(enemyAttack);
        
        if (cr.enemyDied)
        {
            player.SetInCombat(false); 
            
            map.RemoveEnemyFromTile(player.GetX(), player.GetY());
            enemies.Remove(enemyId);
            player.SetNearbyEnemy(null);
            
            EnemyDiedData enemyDied = new EnemyDiedData(enemyId, playerId);
            result.Add(enemyDied);
        }
        if (cr.playerDied)
        {
            player.SetInCombat(false); 
            PlayerDiedData playerDied = new PlayerDiedData(playerId, enemyId);
            result.Add(playerDied);
        }
        
        return result;
    }
    
    public IReadOnlyList<IEventData> KillPlayer(int playerId)
    {
        Player player = players[playerId];
        players.Remove(playerId);
        player.SetInCombat(false);
        var enemy = (EnemyBase)player.GetNearbyEnemy()!;
        return [new PlayerDiedData(playerId, enemy.GetId())];
    }

    public IReadOnlyList<IEventData> EnemyAutoAttack(int enemyId, int playerId)
    {
        if (!players.TryGetValue(playerId, out var player))
            return [new ErrorData(playerId, "Invalid player")];
        if (!enemies.TryGetValue(enemyId, out var enemy))
            return [new ErrorData(playerId, "Invalid enemy")];
        
        int damage = enemy.GetDamage();
        player.DecreaseHealth(damage);
        
        var events = new List<IEventData>()
        {
            new EnemyAttackData(playerId, enemyId, damage)
        };

        if (player.GetHealth() <= 0)
        {
            players.Remove(playerId);
            events.Add(new PlayerDiedData(playerId, enemyId));
        }
        
        return events;
    }

    public List<ItemBase> GetPlayerItems(int playerId)
    {
        Player player = players[playerId];
        return player.GetEquipment().GetInventory();
    }

    public List<IItem> GetItemsFromPlayerTile(int playerId)
    {
        Player player = players[playerId];
        Tile tile = map.GetTile(player.GetX(), player.GetY());
        return tile.GetTileItems();
    }
}