using GameBeta.Model.Entities;
using GameBeta.Model.Items;
using GameBeta.Model.PlayerCode;

namespace GameBeta.Model.World;

public class Tile
{
    private bool _isWall;
    private bool _isEnemy;
    private readonly List<IItem> _items = new List<IItem>();
    private IEnemy? _enemy = null;
    
    private IEnemy? _nearbyEnemy = null;
    public int NearbyEnemyX = -1;
    public int NearbyEnemyY = -1;
    
    private bool _enemyNearby = false;

    public void SetEnemyNearby(IEnemy? nearbyEnemy, int enemyX, int enemyY)
    {
        _enemyNearby = true;
        _nearbyEnemy = nearbyEnemy;
        NearbyEnemyX = enemyX;
        NearbyEnemyY = enemyY;
    }
    public void RemoveEnemyNearby()
    {
        _enemyNearby = false;   
        _nearbyEnemy = null;
        NearbyEnemyX = -1;
        NearbyEnemyY = -1;
    }
    public bool IsEnemyNearby() => _enemyNearby;
    public IEnemy? GetNearbyEnemy() => _nearbyEnemy;
    public IEnemy? GetEnemy() => _enemy;

    public void SetEnemy(IEnemy? enemy)
    {
        _enemy = enemy;
        _isEnemy = true;
    }

    public void RemoveEnemy()
    {
        _enemy = null;
        _isEnemy = false;
    }

    public Tile(string type)
    {
        switch (type)
        {
            case "wall":
                _isWall = true;
                _isEnemy = false;
                break;
            default:
                _isWall = false;
                _isEnemy = false;
                break;
        }
    }
    public string GetSymbol()
    {
        if (_isWall) 
            return "\u2588";
        else if (_isEnemy)
            return _enemy.GetSymbol();
        else if(_items.Count == 0) 
            return " ";
        else 
            return $"{_items[0].GetSymbol()}";
    }
    
    public void AddItemToTile(IItem item) => _items.Add(item);
    public IItem RemoveItemFromTile(int ind)
    {
        if (ind > _items.Count - 1)
        {
            throw new IndexOutOfRangeException("Item index out of range");
        }
        IItem item = _items[ind];
        _items.RemoveAt(ind);
        return item;
    }

    public void AddEnemyToTile(IEnemy enemy)
    {
        _enemy = enemy;
        _isEnemy = true;
    }

    public bool IsWalkable() => (Player.Godmode) || (_isWall == false && _isEnemy == false);
    public List<IItem> GetTileItems() => _items;
    public bool IsWall() => _isWall;
    public bool HasEnemy() => _isEnemy;
}