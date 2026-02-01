using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model.Entities.Behaviors;

public class EnemyBehavior(IBehaviorStrategy strategy)
{
    private IBehaviorStrategy _currentStrategy = strategy;
    
    public void SetStrategy(IBehaviorStrategy strategy) => _currentStrategy = strategy;
    public Direction? ComputeMove(EnemyBase enemy, Map map, IEnumerable<Player> players)
        => _currentStrategy.ComputeMove(enemy, map, players);
    public bool ShouldAttack(IEnemy enemy)
        => _currentStrategy.ShouldAttack(enemy);
}