using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class DropItemHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection && key == 'o')
        {
            var inv = ctrl.GetInventoryItems();
            if (inv.Count == 0)
            {
                state.lastInvalidKey = key;
                return new ActionResult(null, "Item drop cancelled");
            }
            if (inv.Count == 1)
            {
                var action = new DropItemAction
                {
                    playerId = state.playerId,
                    itemId = inv[0]
                };
                var dict = ctrl.GetItems();
                string desc = $"Player dropped {dict[inv[0]].GetShortName()}";
                return new ActionResult(action, desc);
            }
            state.itemPickupSelection = ("Drop which item?", inv.Count);
            state.selectionOptions = inv;
            state.menuInputSelection = true;
            state.multipleItemDropSelection = true;
            return null;
        }
        return Next(key, state);
    }
}