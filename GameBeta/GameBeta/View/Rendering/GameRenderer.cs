using GameBeta.Controller.Input_Handling;
using GameBeta.Model;
using GameBeta.Model.Events;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.View.Rendering;
public class GameRenderer
{
    private GameRenderer(Player player, Map map, ClientState clientState)
    {
        _player = player;
        _map = map;
        _mapRenderer = new MapRenderer(map); 
        _sidebarRenderer = new SidebarRenderer(_player);
        _controlsRenderer = new ControlsRenderer();
        _combatRenderer = new CombatRenderer(_player);
        _clientState = clientState;
    }

    private static GameRenderer? _instance;
    
    public static GameRenderer GetInstance(Player player, Map map, ClientState clientState)
    {
        if (_instance == null)
        {
            _instance = new GameRenderer(player, map, clientState);
        }
        else
        {
            _instance._player = player;
            _instance._map = map;
            _instance._clientState = clientState;
        }
        return _instance;
    }
    
    private Map _map;
    private Player _player;
    
    private readonly MapRenderer _mapRenderer;
    private readonly SidebarRenderer _sidebarRenderer;
    private readonly ControlsRenderer _controlsRenderer;
    private readonly CombatRenderer _combatRenderer;
    private ClientState _clientState;
    
    private string _lastPerformedAction = "None";
    public void SetLastPerformedAction(string action) => _lastPerformedAction = action;
    public void ClearBattleFrame() => _combatRenderer.ClearBattleFrame();
    private void RenderInstructions()
    {
        bool itemPickup = _map.GetTile(_player.GetX(), _player.GetY()).GetTileItems().Count > 0;
        bool emptyInventory = _player.GetInventoryCount() == 0;
        bool emptyHands = _player.AreHandsEmpty();
        bool availablePotions = _player.AreAvailablePotions();
        bool nearbyEnemy = _player.GetNearbyEnemy() != null;
        
        _controlsRenderer.RenderInstructions(itemPickup, emptyInventory, emptyHands, availablePotions, nearbyEnemy, _lastPerformedAction);
    }

    public void ShowGameOver()
    {
        Console.Clear();
        string msg = "You have died! Press any key to exit.";
        Console.SetCursorPosition((Console.WindowWidth - msg.Length) / 2, (Console.WindowHeight - 1) / 2);
        Console.WriteLine(msg);
        InputReader.ReadAnyKey();
    }

    public void ShowError(string msg)
    {
        Console.Clear();
        Console.SetCursorPosition((Console.WindowWidth - msg.Length) / 2, (Console.WindowHeight - 1) / 2);
        Console.WriteLine(msg);
    }
    
    public void ClearConsole() => Console.Clear();

    public void ShowInstructions(List<string> instructions)
    {
        foreach (var instruction in instructions)
        {
            Console.WriteLine(instruction);
        }
    }

    public void RenderGameState(ClientState clientState, List<Player> players)
    {
        Console.SetCursorPosition(0, 0);
        _mapRenderer.RenderMap(players);
        _sidebarRenderer.RenderSidebar(_map.GetTile(_player.GetX(), _player.GetY()), clientState);
        RenderInstructions();
        if(clientState.isInBattle)
            _combatRenderer.RenderBattle();
        else
            _combatRenderer.ClearBattleFrame();
    }

    public void RefreshMap(List<Player> players)
    {
        _mapRenderer.RenderMap(players);
    }
}