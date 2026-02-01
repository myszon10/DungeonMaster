using System.Text.Json;
using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class QuitHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (key == 'q')
        {
            state.isAlive = false;
            
            var action = new QuitAction
            {
                playerId = state.playerId
            };
            string desc = $"Player quit the game";
            return new ActionResult(action, desc);
        }
        return Next(key, state);
    }
}