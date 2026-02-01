using GameBeta.Controller.Input_Handling.Handler_Chain;
using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling;

public class InputHandler(BaseHandler handler, ClientState state)
{
    private ActionResult? _lastAction;

    public ActionResult? GetLastAction() => _lastAction;

    public ActionResult? HandleInput(char key)
    {
        _lastAction = handler.Handle(key, state);
        return _lastAction;
    }
}
