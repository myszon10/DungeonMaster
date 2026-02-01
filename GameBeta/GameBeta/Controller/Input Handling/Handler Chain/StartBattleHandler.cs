using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class StartBattleHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (key == 'x') 
        {
            state.menuInputSelection = false;
            state.multipleItemPickupSelection = false;
            state.multipleItemDropSelection = false;
            state.multipleItemEquipSelection = false;
            state.multiplePotionUseSelection = false;
            state.selectionOptions.Clear();
            
            int enemyId = ctrl.GetNearbyEnemy();
            if (enemyId == -1)
            {
                state.lastInvalidKey = key;
                return new ActionResult(null, "No enemy to battle");
            }
            
            state.isInBattle = true;

            var action = new StartAttackAction
            {
                enemyId = enemyId,
                playerId = state.playerId
            };

            var dict = ctrl.GetEnemies();
            string desc = $"Started battle with {dict[enemyId].ToString()}";
            return new ActionResult(action, desc);
        }

        return Next(key, state);
    }
}