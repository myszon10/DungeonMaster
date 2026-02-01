using GameBeta.Model;
using GameBeta.Model.Entities;

namespace GameBeta;

public class EnemyMovementController(GameModel model, EnemyBehaviorManager behaviorManager)
{
    // events for moving enemies and attacking the player
    public IEnumerable<IEventData> ProcessEnemies()
    {
        var events = new List<IEventData>();

        foreach (var kv in model.Enemies)
        {
            var enemy =  (EnemyBase)kv.Value;
            var dir = enemy.ComputeMove(model.Map, model.Players.Values);

            if (dir.HasValue)
            {
                int oldX = enemy.GetX(), oldY = enemy.GetY();
                bool moved = model.Map.TryMoveEnemy(enemy, dir.Value);
                if (moved)
                {
                    events.Add(new EnemyMovedData(
                        enemy.GetId(),
                        oldX, oldY,
                        enemy.GetX(), enemy.GetY()
                        ));
                }
            }

            foreach (var player in model.Players.Values)
            {
                bool nextTo = Math.Abs(enemy.GetX() - player.GetX()) + Math.Abs(enemy.GetY() - player.GetY()) == 1;

                if (nextTo && enemy.ShouldAttack())
                {
                    events.AddRange(model.EnemyAutoAttack(enemy.GetId(), player.playerId));
                }
            }
        }
        
        return events;
    }
}