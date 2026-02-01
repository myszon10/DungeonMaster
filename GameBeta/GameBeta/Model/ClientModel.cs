using GameBeta.Model.Entities;
using GameBeta.Model.Events;
using GameBeta.Model.Items;
using GameBeta.Model.Items.Potions;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model;

public class ClientModel(ClientState state)
{
    private Dictionary<int, Player> _players = new();
    private Dictionary<int, IEnemy> _enemies = new();
    private Dictionary<int, IItem> _items = new();
    private readonly Map _map = new();

    public List<Player> GetPlayers() => _players.Values.ToList();
    public Dictionary<int, IItem> GetItems() => _items;
    public Dictionary<int, IEnemy> GetEnemies() => _enemies;
    
    public void ApplySnapshot(SnapshotDto dto)
    {
        _players.Clear();
        _enemies.Clear();
        _items.Clear();
        
        // Tiles (walls/empty spaces)
        List<TileDto> tiles = dto.map;
        foreach (var tile in tiles)
        {
            if (tile.isWall)
                _map.SetTileToWall(tile.x, tile.y);
            else
                _map.SetEmptyTile(tile.x, tile.y);
        }
        // Players
        foreach (var player in dto.players)
        {
            EventManager mgr = new EventManager();
            _players[player.id] = new Player((player.x, player.y), mgr);
        }
        // Enemies
        foreach (var enemyData in dto.enemies)
        {
            var instance = enemyData.enemy;
            _enemies[enemyData.id] = instance;
            _map.AddEnemyToTile(enemyData.x, enemyData.y, instance);
        }
        // Items
        foreach (var itemData in dto.items)
        {
            var instance = itemData.item;
            _items[instance.GetId()] = instance;
            _map.AddItemToTile(itemData.x, itemData.y, instance);
        }
    }

    public void ApplyDelta(UpdateDto delta)
    {
        foreach(var evt in delta.updates)
            evt.ApplyTo(this);
    }

    private void CheckPlayer(int playerId)
    {
        if(!_players.ContainsKey(playerId))
            throw new Exception($"Player {playerId} not found");
    }
    private void CheckItem(int itemId)
    {
        if (!_items.ContainsKey(itemId))
            throw new Exception($"Item {itemId} not found");
    }
    private void CheckEnemy(int enemyId)
    {
        if (!_enemies.ContainsKey(enemyId))
            throw new Exception($"Enemy {enemyId} not found");
    }
    public void HandlePlayerMoved(PlayerMovedData data)
    {
        CheckPlayer(data.playerId);
        Player player = _players[data.playerId];
        int x = data.toX, y = data.toY;

        player.MoveTo(x, y);

        if (_map.IsEnemyNearbyTile(x, y))
        {
            var enemy = _map.GetTile(x, y).GetNearbyEnemy();
            player.SetNearbyEnemy(enemy);
        }
        else
        {
            player.SetNearbyEnemy(null);
        }
    }

    public void HandleEnemyMoved(EnemyMovedData d)
    {
        _map.RemoveEnemyFromCords(d.fromX, d.fromY);
        var enemy = _enemies[d.enemyId];
        _map.AddEnemyToTile(d.toX, d.toY, enemy);
    }
    public void HandleItemPickedUp(ItemPickedUpData data)
    {
        CheckPlayer(data.playerId);
        CheckItem(data.itemId);
        Player player = _players[data.playerId];
        IItem item = _items[data.itemId];
        player.PickUpItem(item);
        int itemIndex = _map.GetTile(player.GetX(),player.GetY()).GetTileItems().IndexOf(item);
        _map.RemoveItemAt(player.GetX(), player.GetY(), itemIndex);
    }
    public void HandleItemDropped(ItemDroppedData data)
    {
        CheckPlayer(data.playerId);
        CheckItem(data.itemId);
        Player player = _players[data.playerId];
        IItem item = _items[data.itemId];
        int itemInventoryInd = player.GetEquipment().GetInventory().IndexOf((ItemBase)item);
        player.DropItem(itemInventoryInd);
        _map.AddItemToTile(player.GetX(), player.GetY(), item);
    }
    public void HandleItemDroppedAll(ItemDroppedAllData data)
    {
        CheckPlayer(data.playerId);
        Player player = _players[data.playerId];
        var items = player.GetEquipment().GetInventory();
        while (items.Count > 0)
        {
            IItem item = player.DropItem(0);
            _map.AddItemToTile(player.GetX(), player.GetY(), item);
        }
    }
    public void HandlePotionDrank(PotionDrankData data)
    {
        CheckPlayer(data.playerId);
        CheckItem(data.potionId);
        Player player = _players[data.playerId];
        IItem item = _items[data.potionId];
        int potionIndex = player.GetEquipment().GetAvailablePotions().IndexOf((PotionBase)item);
        player.UsePotion(potionIndex);
    }
    public void HandleItemEquipped(ItemEquippedData data)
    {
        CheckPlayer(data.playerId);
        CheckItem(data.itemId);
        Player player = _players[data.playerId];
        IItem item = _items[data.itemId];
        int itemInventoryInd = player.GetEquipment().GetInventory().IndexOf((ItemBase)item);
        player.EquipItem(data.hand, itemInventoryInd);
        state.menuInputSelection = false;
    }
    public void HandleClearHands(ClearHandsData data)
    {
        CheckPlayer(data.playerId);
        _players[data.playerId].ClearHands();
    }
    public void HandleStartAttack(StartAttackData data)
    {
        CheckPlayer(data.playerId);
        CheckEnemy(data.enemyId);
        var p = _players[data.playerId];
        var e = _enemies[data.enemyId];
        p.SetNearbyEnemy(e);
        _map.GetTile(p.GetX(), p.GetY()).SetEnemyNearby(e, e.GetX(), e.GetY());
    }
    public void HandleEnemyAttack(EnemyAttackData data)
    {
        CheckPlayer(data.playerId);
        _players[data.playerId].DecreaseHealth(data.damage);
    }
    public void HandlePlayerAttack(PlayerAttackData data)
    {
        CheckEnemy(data.enemyId);
        ((EnemyBase)_enemies[data.enemyId]).DecreaseHealth(data.damage);
    }
    public void HandleEnemyDied(EnemyDiedData data)
    {
        CheckEnemy(data.enemyId);
        var player = _players[data.playerId];
        _map.RemoveEnemyFromTile(player.GetX(), player.GetY());
        _enemies.Remove(data.enemyId);
        state.isInBattle = false;
        
        foreach(var pl in _players.Values)
        {
            var nb = pl.GetNearbyEnemy();
            if (nb != null && ((EnemyBase)nb).GetId() == data.enemyId)
                pl.SetNearbyEnemy(null);
        }
    }
    public void HandlePlayerDied(PlayerDiedData data)
    {
        _players.Remove(data.playerId);
        if (data.playerId == state.playerId)
            state.isInBattle = false;
        if (data.playerId == state.playerId)
        {
            state.isAlive = false;
        }
    }
    public void HandlePotionDurationUpdate(PotionDurationUpdate d)
    {
        CheckPlayer(d.playerId);
        _players[d.playerId].TickPotions();
    }
    
    public void HandleError(ErrorData data)
    {
        throw new Exception($"[Server Error] Player {data.playerId}: {data.error}");
    }

    public List<int> GetItemsAt(int playerId)
    {
        CheckPlayer(playerId);
        var player = _players[playerId];
        var tile = _map.GetTile(player.GetX(), player.GetY());
        var items = tile.GetTileItems();
        var itemIds = new List<int>();
        foreach (var item in items)
        {
            itemIds.Add(item.GetId());
        }
        return itemIds;
    }

    public List<int> GetInventoryOf(int playerId)
    {
        CheckPlayer(playerId);
        var player = _players[playerId];
        var inventory = player.GetEquipment().GetInventory();
        var itemIds = new List<int>();
        foreach (var item in inventory)
        {
            itemIds.Add(item.GetId());
        }
        return itemIds;
    }

    public int GetNearbyEnemy(int playerId)
    {
        CheckPlayer(playerId);
        var player = _players[playerId];
        var enemy = (EnemyBase?)player.GetNearbyEnemy();
        if (enemy == null)
            return -1;
        return enemy.GetId();
    }
    
    public Player GetPlayer(int playerId)
    {
        CheckPlayer(playerId);
        return _players[playerId];
    }
    public Map GetMap() => _map;

    public List<int> GetAvailablePotions(int playerId)
        => _players[playerId].GetEquipment().GetAvailablePotions()
            .Select(p => p.GetId())
            .ToList();
}
