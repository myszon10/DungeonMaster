using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class ItemPickupHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection && key == 'p')
        {
            var items = ctrl.GetItemsUnderPlayer();
            if (items.Count == 0)
            {
                state.lastInvalidKey = key;
                state.menuInputSelection = false;
                state.multipleItemPickupSelection = false;
                state.selectionOptions.Clear();
                state.itemPickupSelection = (null, 0);
                return Next(key, state); 
            }
            if (items.Count == 1)
            {
                state.menuInputSelection = false;
                state.multipleItemPickupSelection = false;
                state.itemPickupSelection = (null, 0);
                state.selectionOptions.Clear();
                
                var action = new PickUpAction
                {
                    playerId = state.playerId,
                    itemId = items[0]
                };
                var dict = ctrl.GetItems();
                string desc = $"Picked up {dict[items[0]].GetShortName()}";
                return new ActionResult(action, desc);
            }
            state.itemPickupSelection = ("Pick up which item?", items.Count);
            state.selectionOptions = items;
            state.menuInputSelection = true;
            state.multipleItemPickupSelection = true;
            return null;
        }
        return Next(key, state);
    }
}