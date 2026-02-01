using GameBeta.Model.Entities;
using GameBeta.Model.Items;
using GameBeta.Model.Items.Decorators;
using GameBeta.Model.Items.Potions;
using GameBeta.Model.Items.Weapons;
using GameBeta.Model.World;

namespace GameBeta.Model.Generation
{
    public class MapBuilder : IMapBuilder
    {
        private readonly List<(int, int)> _emptySpaces;
        private readonly Map _map;
        private static readonly Random _rng = new Random();
        private readonly (int, int) _playerStartPosition;
        
        public MapBuilder(Map map, int startX, int startY)
        {
            _map = map;
            _emptySpaces = new List<(int, int)>();
            _playerStartPosition = (startX, startY);
        }

        public MapBuilder(int startX, int startY)
            : this(new Map(), startX, startY)
        {
        }

        public Map GetMap() => _map;

        public IMapBuilder BuildEmptyMap()
        {
            for (int y = 0; y < Map.Height; y++)
                for (int x = 0; x < Map.Width; x++)
                    SetTileToFloor(x, y);
            return this;
        }

        public IMapBuilder FillMapWithWalls()
        {
            for (int y = 0; y < Map.Height; y++)
                for (int x = 0; x < Map.Width; x++)
                    if ((x, y) != _playerStartPosition)
                        SetTileToWall(x, y);
            return this;
        }

        public IMapBuilder AddCorridors()
        {
            var (sx, sy) = _playerStartPosition;
            var stack = new Stack<(int, int)>();
            var visited = new bool[Map.Height, Map.Width];

            visited[sy, sx] = true;
            SetTileToFloor(sx, sy);
            stack.Push((sx, sy));

            while (stack.Count > 0)
            {
                var (x, y) = stack.Peek();
                var unvisited = _directions
                    .OrderBy(_ => _rng.Next())
                    .Where(d =>
                    {
                        int nx = x + d.Item1, ny = y + d.Item2;
                        return InBounds(nx, ny) && !visited[ny, nx];
                    }).ToList();

                if (unvisited.Count > 0)
                {
                    var (dx, dy) = unvisited[0];
                    int wx = x + dx/2, wy = y + dy/2;
                    int nx = x + dx, ny = y + dy;
                    SetTileToFloor(wx, wy);
                    SetTileToFloor(nx, ny);
                    visited[ny, nx] = true;
                    stack.Push((nx, ny));
                }
                else stack.Pop();
            }

            return this;
        }

        public IMapBuilder AddRooms(int count, int size)
        {
            for (int i = 0; i < count; i++)
            {
                int rx = _rng.Next(1, Map.Width - size - 1);
                int ry = _rng.Next(1, Map.Height - size - 1);
                CarveRoom(rx, ry, size, size);
            }
            return this;
        }

        public IMapBuilder AddCentralRoom(int sizeX, int sizeY)
        {
            int rx = (Map.Width - sizeX)/2;
            int ry = (Map.Height - sizeY)/2;
            CarveRoom(rx, ry, sizeX, sizeY);
            return this;
        }

        public IMapBuilder AddItems(int count)
        {
            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                IItem item = _rng.Next(_items.Length) switch
                {
                    0 => new Coin(),
                    1 => new Gold(),
                    2 => new Bone(),
                    3 => new Skull(),
                    _ => new Vase()
                };
                AddItemToTile(pos.x, pos.y, item);
            }
            return this;
        }

        public IMapBuilder AddArtifacts(int count)
        {
            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                IItem artifact = new DeathArtifact();
                AddItemToTile(pos.x, pos.y, artifact);
            }

            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                IItem artifact = new FearArtifact();
                AddItemToTile(pos.x, pos.y, artifact);
            }

            return this;
        }

        public IMapBuilder AddWeapons(int count)
        {
            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                IItem item = _rng.Next(_weapons.Length) switch
                {
                    0 => new Dagger(),
                    1 => new Mace(),
                    _ => new LongSword()
                };
                AddItemToTile(pos.x, pos.y, item);
            }
            return this;
        }

        public IMapBuilder AddDecoratedWeapons(int count)
        {
            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                ItemBase item = _rng.Next(_weapons.Length) switch
                {
                    0 => new Dagger(),
                    1 => new Mace(),
                    _ => new LongSword()
                };
                int decoCount = _rng.Next(1, 3);
                for (int j = 0; j < decoCount; j++)
                    item = _rng.Next(_decorators.Length) switch
                    {
                        0 => new LuckyItem(item),
                        1 => new StrongItem(item),
                        _ => new WiseItem(item)
                    };
                AddItemToTile(pos.x, pos.y, item);
            }
            return this;
        }

        public IMapBuilder AddPotions(int count)
        {
            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                PotionBase potion = _rng.Next(_potions.Length) switch
                {
                    0 => new AntidotePotion(),
                    1 => new HealthPotion(),
                    2 => new WisdomPotion(),
                    _ => new RagePotion()
                };
                AddItemToTile(pos.x, pos.y, potion);
            }
            return this;
        }

        public IMapBuilder AddEnemies(int count)
        {
            for (int i = 0; i < count && TryPopEmpty(out var pos); i++)
            {
                IEnemy enemy = (_rng.Next(_enemies.Length) == 0)
                    ? new Goblin(pos.x, pos.y)
                    : new Ork(pos.x, pos.y);
                AddEnemyToTile(pos.x, pos.y, enemy);
            }
            return this;
        }

        private int GetWidth() => Map.Width;
        private int GetHeight() => Map.Height;
        private void AddItemToTile(int x, int y, IItem item) => _map.AddItemToTile(x, y, item);
        private void AddEnemyToTile(int x, int y, IEnemy e) => _map.AddEnemyToTile(x, y, e);

        private void SetTileToFloor(int x, int y)
        {
            _map.SetEmptyTile(x, y);
            if (!_emptySpaces.Contains((x, y)) && (x, y) != _playerStartPosition)
                _emptySpaces.Add((x, y));
        }
        private void SetTileToWall(int x, int y) => _map.SetTile(x, y, new Tile("wall"), _emptySpaces);

        private void CarveRoom(int x1, int y1, int w, int h)
        {
            for (int y = y1; y < y1 + h && y < Map.Height; y++)
                for (int x = x1; x < x1 + w && x < Map.Width; x++)
                    SetTileToFloor(x, y);
        }

        private bool TryPopEmpty(out (int x, int y) pos)
        {
            if (_emptySpaces.Count == 0)
            {
                pos = (-1, -1);
                return false;
            }
            int idx = _rng.Next(_emptySpaces.Count);
            var t = _emptySpaces[idx];
            _emptySpaces.RemoveAt(idx);
            pos = t;
            return true;
        }

        private bool InBounds(int x, int y)
            => x > 0 && x < Map.Width - 1 && y > 0 && y < Map.Height - 1;

        private readonly (int dx, int dy)[] _directions =
        {
            (0, -2), (2, 0), (0, 2), (-2, 0)
        };

        private readonly string[] _items = { "Coin", "Gold", "Bone", "Skull", "Vase" };
        private readonly string[] _artifacts = { "Death", "Fear" };
        private readonly string[] _weapons = { "Dagger", "Mace", "Longsword" };
        private readonly string[] _decorators = { "Lucky", "Strong", "Wise" };
        private readonly string[] _potions = { "Antidote", "Health", "Wisdom", "Rage" };
        private readonly string[] _enemies = { "Goblin", "Ork" };
    }
}
