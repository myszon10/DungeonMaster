using System.Text.Json;
using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class InvalidActionHandler : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        state.lastInvalidKey = key;

        return null; // new ActionResult(null, $"Invalid key: {key}");
    }
}