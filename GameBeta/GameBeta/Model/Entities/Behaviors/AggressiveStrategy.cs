using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model.Entities.Behaviors;

public class AggressiveStrategy : IBehaviorStrategy
{
    public Direction? ComputeMove(EnemyBase enemy, Map map, IEnumerable<Player> players)
    {
        var start = (x: enemy.GetX(), y: enemy.GetY());
        int maxDepth = enemy.VisionRange;
        
        // BFS
        var queue = new Queue<(int x, int y)>();
        var depth = new Dictionary<(int, int), int> { [start] = 0 };
        var parent = new Dictionary<(int, int), (int, int)> { [start] = (-1, -1) };
        queue.Enqueue(start);

        (int x, int y)? target = null; // player to attack
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            int d = depth[cur];
            if (d > maxDepth)
                break;

            if (players.Any(p => p.GetX() == cur.x && p.GetY() == cur.y))
            {
                target = cur;
                break;
            }

            foreach (Direction dir in Enum.GetValues<Direction>())
            {
                var neighbor = map.GetNeighbor(cur.x, cur.y, dir);
                if (!depth.ContainsKey(neighbor) && map.CanWalk(neighbor.x, neighbor.y))
                {
                    depth[neighbor] = d + 1;
                    parent[neighbor] = cur;
                    queue.Enqueue(neighbor);
                }
            }
        }

        // no players found
        if (target == null)
        {
            return null;
        }

        var step = target.Value;
        while (parent[step] != start)
            step = parent[step];

        var result = DirectionFrom(start, step);
        return result;
    }

    public bool ShouldAttack(IEnemy enemy) => true;
    
    private Direction DirectionFrom((int x, int y) from, (int x, int y) to)
        => to.x == from.x 
            ? (to.y < from.y ? Direction.Up : Direction.Down)
            : (to.x < from.x ? Direction.Left : Direction.Right);
}