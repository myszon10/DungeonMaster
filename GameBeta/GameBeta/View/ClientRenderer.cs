using GameBeta.Model;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;
using GameBeta.View.Rendering;

namespace GameBeta.View;

public class ClientRenderer(ClientModel model, ClientState state)
{
    private GameRenderer gr; // przypisywany w pierwszym wywołaniu Render()
    public void SetLastPerformedAction(string msg) => gr.SetLastPerformedAction(msg);
    
    public void RenderWaitingForStart()
    {
        Console.Clear();
        Console.WriteLine("=========================================");
        Console.WriteLine("  Waiting for the host to start the game  ");
        Console.WriteLine("  (please wait for the server operator)  ");
        Console.WriteLine("=========================================");
    }
    public void Render()
    {
        Console.CursorVisible = false;

        var player = model.GetPlayer(state.playerId);
        var map = model.GetMap();

        gr = GameRenderer.GetInstance(player, map, state);
        gr.RenderGameState(state, model.GetPlayers());
    }
    
    public void RenderGameOver() => gr.ShowGameOver();

    public void RefreshMap(List<Player> players)
    {
        Console.SetCursorPosition(0, 0);
        for(int y = 0; y < Map.Height; y++)
        {
            Console.SetCursorPosition(0, y);
            Console.Write(new String(' ', Map.Width));
        }
        Console.SetCursorPosition(0, 0);
        gr.RefreshMap(players);   
    }
    
}