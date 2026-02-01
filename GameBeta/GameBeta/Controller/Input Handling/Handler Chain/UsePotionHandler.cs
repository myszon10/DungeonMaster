using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class UsePotionHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection && key == 'k')
        {
            var potions = ctrl.GetAvailablePotions();
            if (potions.Count == 0)
            {
                state.lastInvalidKey = key;
                return new ActionResult(null, "No potion to use");
            }
            if (potions.Count == 1)
            {
                var action = new DrinkPotionAction
                {
                    playerId = state.playerId,
                    potionId = potions[0]
                };
                var dict = ctrl.GetItems();
                string desc = $"Player used {dict[potions[0]].GetShortName()}";
                return new ActionResult(action, desc);
            }
            state.itemPickupSelection = ("Use which potion?", potions.Count);
            state.menuInputSelection = true;
            state.multiplePotionUseSelection = true;
            return null;
        }
        return Next(key, state);
    }
}