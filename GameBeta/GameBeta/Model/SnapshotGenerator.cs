using GameBeta.Model.Entities;
using GameBeta.Model.Items;
using GameBeta.Model.World;

namespace GameBeta.Model;

public class SnapshotGenerator
{
    public static SnapshotDto Create(GameModel model)
    {
        var snap = new SnapshotDto()
        {
            map = new List<TileDto>(),
            players = new List<PlayerDto>(),
            enemies = new List<EnemySnapshotDto>(),
            items = new List<ItemSnapshotDto>()
        };

        foreach (var kv in model.Players)
        {
            var p = kv.Value;
            snap.players.Add(new PlayerDto
            {
                id = kv.Key,
                x = p.GetX(),
                y = p.GetY()
            });
        }

        // Enemies
        for (int y = 0; y < Map.Height; y++)
        {
            for (int x = 0; x < Map.Width; x++)
            {
                var tile = model.Map.GetTile(x, y);
                var enemy = tile.GetEnemy();
                if (enemy != null)
                {
                    snap.enemies.Add(new EnemySnapshotDto
                    {
                        id = ((EnemyBase)enemy).Id,
                        x = x,
                        y = y,
                        enemy = (EnemyBase)enemy
                    });
                }
            }
        }


        for (int y = 0; y < Map.Height; y++)
        {
            for (int x = 0; x < Map.Width; x++)
            {
                var tile = model.Map.GetTile(x, y);
                
                foreach (var i in tile.GetTileItems())
                {
                    var item = (ItemBase)i;
                    
                    snap.items.Add(new ItemSnapshotDto
                    {
                        x = x,
                        y = y,
                        item = item
                    });
                }
                
                bool isWall = tile.IsWall();
                
                snap.map.Add(new TileDto
                {
                    x = x,
                    y = y,
                    isWall = isWall,
                });
            }
        }
        return snap;
    }
}