using GameBeta.Model.Entities;
using GameBeta.Model.Items;

namespace GameBeta.Model.World;

public class Map
{
    public const int Width = 41;
    public const int Height = 21;

    private readonly Tile[,] _map = new Tile[Height, Width];

    public void SetEmptyTile(int x, int y) => _map[y, x] = new Tile("empty");
    public void SetTileToWall(int x, int y) => _map[y, x] = new Tile("wall");

    public bool SetTile(int x, int y, Tile tile, List<(int, int)> emptySpaces)
    {
        if (!emptySpaces.Contains((x, y)))
            return false;

        _map[y, x] = tile;
        emptySpaces.Remove((x, y));
        return true;
    }
    public void RemoveEnemyFromTile(int x, int y)
    {
        int enemyX = _map[y, x].NearbyEnemyX;
        int enemyY = _map[y, x].NearbyEnemyY;
        _map[enemyY, enemyX].RemoveEnemy();
        if(CheckWithinBounds(enemyX - 1, enemyY)) _map[enemyY, enemyX - 1].RemoveEnemyNearby();
        if(CheckWithinBounds(enemyX + 1, enemyY)) _map[enemyY, enemyX + 1].RemoveEnemyNearby();
        if(CheckWithinBounds(enemyX, enemyY - 1)) _map[enemyY - 1, enemyX].RemoveEnemyNearby();
        if(CheckWithinBounds(enemyX, enemyY + 1)) _map[enemyY + 1, enemyX].RemoveEnemyNearby();
    }

    public void RemoveEnemyFromCords(int x, int y)
    {
        _map[y, x].RemoveEnemy();
        if(CheckWithinBounds(x - 1, y)) _map[y, x - 1].RemoveEnemyNearby();
        if(CheckWithinBounds(x + 1, y)) _map[y, x + 1].RemoveEnemyNearby();
        if(CheckWithinBounds(x, y - 1)) _map[y - 1, x].RemoveEnemyNearby();
        if(CheckWithinBounds(x, y + 1)) _map[y + 1, x].RemoveEnemyNearby();
    }
    public bool IsEnemyNearbyTile(int x, int y) => _map[y, x].IsEnemyNearby();
    public Tile GetTile(int x, int y) => _map[y, x];
    public void RemoveItemAt(int x, int y, int ind) => _map[y, x].GetTileItems().RemoveAt(ind);
    public void AddItemToTile(int x, int y, IItem item) => _map[y, x].AddItemToTile(item);
    public void AddEnemyToTile(int x, int y, IEnemy enemy)
    {
        _map[y, x].SetEnemy(enemy);
        if(CheckWithinBounds(x - 1, y)) _map[y, x - 1].SetEnemyNearby(enemy, x, y);
        if(CheckWithinBounds(x + 1, y)) _map[y, x + 1].SetEnemyNearby(enemy, x, y);
        if(CheckWithinBounds(x, y - 1)) _map[y - 1, x].SetEnemyNearby(enemy, x, y);
        if(CheckWithinBounds(x, y + 1)) _map[y + 1, x].SetEnemyNearby(enemy, x, y);
    }
    public bool CheckWithinBounds(int x, int y) => x is >= 0 and < Width && y is >= 0 and < Height;
    public bool TryMoveEnemy(IEnemy enemy, Direction dir)
    {
        int x = enemy.GetX();
        int y = enemy.GetY();
        int newX = x, newY = y;

        switch (dir)
        {
            case Direction.Up: newY--; break;
            case Direction.Down: newY++; break;
            case Direction.Left: newX--; break;
            case Direction.Right: newX++; break;
        }

        if (!CheckWithinBounds(newX, newY) || !CanWalk(newX, newY))
            return false;

        RemoveEnemyFromCords(x, y);
        AddEnemyToTile(newX, newY, enemy);
        enemy.SetPosition(newX, newY);
        return true;
    }

    public (int x, int y) GetNeighbor(int x, int y, Direction dir) => dir switch
    {
        Direction.Up => (x, y - 1),
        Direction.Down => (x, y + 1),
        Direction.Left => (x - 1, y),
        Direction.Right => (x + 1, y),
        _ => (x, y)
    };

    public bool CanWalk(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height) return false;
        var tile = _map[y, x];
        return !tile.HasEnemy() && !tile.IsWall();
    }
}