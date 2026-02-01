using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model.Entities.Behaviors;

public interface IBehaviorStrategy
{
    Direction? ComputeMove(EnemyBase enemy, Map map, IEnumerable<Player> players);
    bool ShouldAttack(IEnemy enemy);
}