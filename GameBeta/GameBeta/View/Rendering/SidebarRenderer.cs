using System.Text;
using GameBeta.Model;
using GameBeta.Model.Entities;
using GameBeta.Model.Items;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;

namespace GameBeta.View.Rendering;

public class SidebarRenderer(Player player)
{
    private int _lineCounter;
    private int _screenWidth = Console.WindowWidth;
    private readonly StringBuilder _sb = new StringBuilder();
    
    private void RenderLine(string line)
    {
        _screenWidth = Console.WindowWidth;
        _sb.Clear();
        _sb.Append(" │ ");
        _sb.Append(line);
        Console.SetCursorPosition(Map.Width, _lineCounter);

        if (_screenWidth - _sb.Length - Map.Width - CombatRenderer.MaxFrameWidth < 0)
        {
            throw new Exception("Screen width is too small to render the sidebar.");
        }
        _sb.Append(new String(' ', _screenWidth - _sb.Length - Map.Width - CombatRenderer.MaxFrameWidth));
        
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(_sb);
        Console.ResetColor();
        _lineCounter++;
    }
    private void RenderStats()
    {
        Attributes attributes = player.GetEffectiveAttributes();
        RenderLine("Hero Attributes:");
        RenderLine($"Health: {attributes.Health}");
        RenderLine($"Power: {attributes.Power}");
        RenderLine($"Agility: {attributes.Agility}");
        RenderLine($"Luck: {attributes.Luck}");
        RenderLine($"Aggression: {attributes.Aggression}");
        RenderLine($"Wisdom: {attributes.Wisdom}");
        RenderLine("════════════════════");
    }
    private void RenderMoney()
    {
        RenderLine($"Coins: {player.GetCoinCount()}  Gold: {player.GetGoldCount()}");
        RenderLine("════════════════════");
    }
    private void RenderHands()
    {
        (IItem? lH, IItem? rH) = player.GetHands();
        string? leftHand = lH == null ? "Empty" : lH.ToString();
        string? rightHand = rH == null ? "Empty" : rH.ToString();
        
        RenderLine($"Right Hand: {rightHand}");
        RenderLine($"Left Hand: {leftHand}");
        RenderLine("════════════════════");
    }
    private void RenderInventory()
    {
        RenderLine("Inventory:");
        for (int i = 0; i < player.GetInventoryCount(); i++)
        {
            RenderLine($"{i + 1}. {player.GetEquipment().GetInventory()[i]}");
        }
        RenderLine("════════════════════");
    }
    private void RenderItemsToPickup(Tile currentTile)
    {
        if(currentTile.GetTileItems().Count == 0)
            return;
        
        RenderLine("Available items to pick up:");
        List<IItem> itemsToPickup = currentTile.GetTileItems();
        for (int i = 0; i < itemsToPickup.Count; i++)
        {
            RenderLine($"{i + 1}. {itemsToPickup[i]}");
        }
    }
    private void RenderActiveBuffs()
    {
        List<string> activeBuffs = player.GetBuffs();
        if (activeBuffs.Count == 0)
            return;
        RenderLine("Active buffs:");
        for (int i = 0; i < activeBuffs.Count; i++)
        {
            RenderLine($"{i + 1}. {activeBuffs[i]}");
        }
        RenderLine("════════════════════");
    }
    private void RenderEnemyWarning()
    {
        IEnemy? enemy = player.GetNearbyEnemy();
        if (enemy == null || player.IsInCombat())
            return;
        
        RenderLine($"Warning! Enemy {enemy} nearby!");
    }
    public void RenderSidebar(Tile currentTile, ClientState clientState)
    {
        _lineCounter = 0;
        RenderStats();
        RenderActiveBuffs();
        RenderMoney();
        RenderHands();
        RenderInventory();
        RenderItemsToPickup(currentTile);
        
        if(clientState.itemPickupSelection.question != null)
        {
            string? question = clientState.itemPickupSelection.question;
            int count = clientState.itemPickupSelection.count;
            RenderLine($"{question} (1-{count}), 0 to cancel");
        }
        
        RenderEnemyWarning();
        
        for (int i = _lineCounter; i < Console.WindowHeight; i++)
        {
            Console.SetCursorPosition(Map.Width, i);
            Console.Write(new string(' ', Console.WindowWidth - Map.Width - CombatRenderer.MaxFrameWidth));
        }
    }
}