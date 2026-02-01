using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class ChoiceSelectHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (state.menuInputSelection && char.IsDigit(key))
        {
            int idx = key - '1';
            if (idx < 0 || idx >= state.selectionOptions.Count)
            {
                state.lastInvalidKey = key;
                state.itemPickupSelection = (null, 0);
                state.selectionOptions.Clear();
                return new ActionResult(null, "Selection cancelled");
            }
            int id = state.selectionOptions[idx];
            if (state.multipleItemPickupSelection)
            {
                state.menuInputSelection = false;
                state.multipleItemPickupSelection = false;
                state.itemPickupSelection = (null, 0);
                state.selectionOptions.Clear();
                var action = new PickUpAction
                {
                    playerId = state.playerId,
                    itemId = id
                };
                var dict = ctrl.GetItems();
                string desc = $"Player picked up {dict[id].GetShortName()}";
                return new ActionResult(action, desc);
            }
            if (state.multipleItemDropSelection)
            {
                state.menuInputSelection = false;
                state.multipleItemDropSelection = false;
                state.itemPickupSelection = (null, 0);
                state.selectionOptions.Clear();
                var action = new DropItemAction
                {
                    playerId = state.playerId,
                    itemId = id
                };
                var dict = ctrl.GetItems();
                string desc = $"Player dropped {dict[id].GetShortName()}";
                return new ActionResult(action, desc);
            }
            if (state.multipleItemEquipSelection)
            {
                state.menuInputSelection = false;
                state.multipleItemEquipSelection = false;
                state.itemPickupSelection = (null, 0);
                state.selectionOptions.Clear();
                var action = new EquipAction
                {
                    playerId = state.playerId,
                    itemId = id,
                    hand = state.equipHand
                };
                var dict = ctrl.GetItems();
                string hand = state.equipHand == 'l' ? "left" : "right";
                string desc = $"Player equipped {dict[id].GetShortName()} to {hand} hand";
                return new ActionResult(action, desc);
            }
            if (state.multiplePotionUseSelection)
            {
                state.menuInputSelection = false;
                state.multiplePotionUseSelection = false;
                state.itemPickupSelection = (null, 0);
                state.selectionOptions.Clear();
                var action = new DrinkPotionAction
                {
                    playerId = state.playerId,
                    potionId = id
                };
                var dict = ctrl.GetItems();
                string desc = $"Player drank {dict[id].GetShortName()}";
                return new ActionResult(action, desc);
            }
        }
        return Next(key, state);
    }
}