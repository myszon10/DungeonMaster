using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class ClearHandsHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection && key == 'i')
        {
            var action = new ClearHandsAction
            {
                playerId = state.playerId
            };
            string desc = $"Player cleared hands";
            return new ActionResult(action, desc);
        }

        return Next(key, state);
    }
}