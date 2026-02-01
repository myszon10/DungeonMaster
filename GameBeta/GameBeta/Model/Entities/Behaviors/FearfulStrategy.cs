using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model.Entities.Behaviors;

public class FearfulStrategy : IBehaviorStrategy
{
    public Direction? ComputeMove(EnemyBase enemy, Map map, IEnumerable<Player> players)
    {
        var start = (x: enemy.GetX(), y: enemy.GetY());
        int maxDepth = enemy.VisionRange;
        
        // check if any players are in vision range
        var closePlayers = players
            .Where(p => Math.Abs(p.GetX() - start.x) + Math.Abs(p.GetY() - start.y) <= maxDepth)
            .ToList();
        if (!closePlayers.Any())
            return null;
        
        var queue = new Queue<(int x,int y)>();
        var depth = new Dictionary<(int,int),int> { [start] = 0 };
        var parent = new Dictionary<(int,int),(int,int)> { [start] = (-1,-1) };
        queue.Enqueue(start);

        var reachable = new List<(int x,int y)>();
        
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            int d = depth[cur];
            if (d >= maxDepth) continue;

            reachable.Add(cur);
            foreach (Direction dir in Enum.GetValues<Direction>())
            {
                var neigh = map.GetNeighbor(cur.x, cur.y, dir);
                if (!depth.ContainsKey(neigh) && map.CanWalk(neigh.x, neigh.y))
                {
                    depth[neigh] = d + 1;
                    parent[neigh] = cur;
                    queue.Enqueue(neigh);
                }
            }
        }
        
        // furthest tile
        var best = reachable
            .OrderByDescending(pos => closePlayers.Min(p =>
                Math.Abs(p.GetX() - pos.x) + Math.Abs(p.GetY() - pos.y)))
            .FirstOrDefault();

        if (best == start)
            return null;
        
        var step = best;
        while (parent[step] != start)
            step = parent[step];

        return DirectionFrom(start, step);
    }

    public bool ShouldAttack(IEnemy enemy) => false;
    
    private Direction DirectionFrom((int x,int y) from, (int x,int y) to)
        => to.x == from.x
            ? (to.y < from.y ? Direction.Up : Direction.Down)
            : (to.x < from.x ? Direction.Left : Direction.Right); 
}