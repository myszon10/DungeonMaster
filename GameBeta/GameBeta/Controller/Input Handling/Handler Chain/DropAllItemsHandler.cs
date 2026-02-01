using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class DropAllItemsHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection && key == 'm')
        {
            var action = new DropAllItemsAction
            {
                playerId = state.playerId
            };
            string desc = $"Player dropped all items";
            return new ActionResult(action, desc);
        }
        return Next(key, state);
    }
}