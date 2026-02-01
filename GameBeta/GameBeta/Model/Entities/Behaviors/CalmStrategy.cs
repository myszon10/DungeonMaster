using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.Model.Entities.Behaviors;

public class CalmStrategy : IBehaviorStrategy
{
    public Direction? ComputeMove(EnemyBase enemy, Map map, IEnumerable<Player> players) => null;

    public bool ShouldAttack(IEnemy enemy) => false;
}