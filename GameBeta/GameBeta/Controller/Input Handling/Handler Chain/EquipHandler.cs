using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class EquipHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection && key is 'l' or 'r')
        {
            var inv = ctrl.GetInventoryItems();
            if (inv.Count == 0)
            {
                state.lastInvalidKey = key;
                return new ActionResult(null, "Item equip cancelled");
            }
            if (inv.Count == 1)
            {
                var action = new EquipAction
                {
                    playerId = state.playerId,
                    itemId = inv[0],
                    hand = key
                };
                var dict = ctrl.GetItems();
                string hand = key == 'l' ? "left" : "right";
                string desc = $"Player equipped {dict[inv[0]].GetShortName()} to {hand} hand";
                return new ActionResult(action, desc);
            }
            state.itemPickupSelection = ("Equip which item?", inv.Count);
            state.selectionOptions = inv;
            state.menuInputSelection = true;
            state.multipleItemEquipSelection = true;
            state.equipHand = key;
            return null;
        }
        return Next(key, state);
    }
}