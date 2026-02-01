using GameBeta.Model;

namespace GameBeta.Controller.Input_Handling.Handler_Chain;

public class MoveHandler(ClientController ctrl) : BaseHandler
{
    public override ActionResult? Handle(char key, ClientState state)
    {
        if (!state.menuInputSelection)
        {
            Direction? dir = key switch
            {
                'w' => Direction.Up,
                's' => Direction.Down,
                'a' => Direction.Left,
                'd' => Direction.Right,
                _ => null
            };
            if (dir != null)
            {
                var action = new MoveAction
                {
                    playerId = state.playerId,
                    direction = dir.Value
                };
                string direction = key switch
                {
                    'w' => "up",
                    's' => "down",
                    'a' => "left",
                    _ => "right",
                };
                string desc = $"Player moved {direction}";
                return new ActionResult(action, desc);
            }
        }
        return Next(key, state);
    }
}