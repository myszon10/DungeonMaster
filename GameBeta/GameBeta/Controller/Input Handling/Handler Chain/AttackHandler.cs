using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class AttackHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (state.isInBattle && !state.menuInputSelection && (key is '1' or '2' or '3'))
        {
            int attackType = key - '0';
            int enemyId = ctrl.GetNearbyEnemy();
            if (enemyId < 0)
            {
                state.lastInvalidKey = key;
                return new ActionResult(null, "No enemy to attack");
            }
            var action = new AttackAction
            {
                playerId = state.playerId,
                enemyId = enemyId,
                attackType = attackType
            };
            string attack = attackType switch
            {
                1 => "normal",
                2 => "hidden",
                _ => "magic"
            };
            string desc = $"Player used {attack} attack";
            return new ActionResult(action, desc);
        }
        return Next(key, state);
    }
}