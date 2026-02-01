using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public record ActionResult(PlayerAction? Action, string Description);

public abstract class BaseHandler
{
    private BaseHandler? _next;

    public BaseHandler SetNext(BaseHandler next)
    {
        _next = next;
        return next;
    }

    public abstract ActionResult? Handle(char key, ClientState state);

    protected ActionResult? Next(char key, ClientState state)
    {
        return _next?.Handle(key, state);
    }
}