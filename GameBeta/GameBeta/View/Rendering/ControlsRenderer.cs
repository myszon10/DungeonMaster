using GameBeta.Model.World;

namespace GameBeta.View.Rendering;

public class ControlsRenderer
{
    private readonly Dictionary<string, string> _actions = new Dictionary<string, string>
    {
        { "Move", "Move (W/A/S/D), " },
        { "PickUp", "Pick up item (P), " },
        { "Potions", "Use potion (K)" },
        { "DropItem", "Drop item (O), " },
        { "DropAll", "Drop all items (M), " },
        { "MoveToRight", "Move item to right hand (R), " },
        { "MoveToLeft", "Move item to left hand (L), " },
        { "ClearHands", "Move item(s) from hands to inventory (I), " },
        { "Attack", "Attack enemy (X), " },
        { "Quit", "Quit (Q)" }
    };

    private readonly string[] _itemActions = { "DropItem", "DropAll", "MoveToRight", "MoveToLeft" };
    private readonly int _startWritingY = Map.Height + 1;

    public void RenderInstructions(
        bool itemPickup, bool emptyInventory, bool emptyHands, bool availablePotions,
        bool nearbyEnemy, string lastPerformedAction)
    {
        ClearPreviousInstructions();
        Console.SetCursorPosition(0, _startWritingY);
        int cursorPosY = _startWritingY;
        
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write($"--- Last action: ---");
        cursorPosY++;
        Console.SetCursorPosition(0, cursorPosY);
        
        // Splitting the last performed action into words so they fit the map width
        foreach (var word in lastPerformedAction.Split(' '))
        {
            if (Console.CursorLeft + word.Length > Map.Width - 1)
            {
                cursorPosY++;
                Console.SetCursorPosition(0, cursorPosY);
            }

            Console.Write((Console.CursorLeft > 0 ? " " : "") + word);
        }
        cursorPosY += 2;
        Console.ResetColor();

        Console.SetCursorPosition(0, cursorPosY);

        int lineLimit = Map.Width;
        int currentLineWidth = 0;
        
        Console.Write("Available actions: ");
        cursorPosY++;
        Console.SetCursorPosition(0, cursorPosY);
        foreach (var kvp in _actions)
        {
            string key = kvp.Key;
            if (key == "PickUp" && itemPickup == false)
                continue;
            if (key == "Potions" && availablePotions == false)
                continue;
            if (_itemActions.Contains(key) && emptyInventory)
                continue;
            if (key == "ClearHands" && emptyHands)
                continue;
            if (key == "Attack" && nearbyEnemy == false)
                continue;
            
            string action = kvp.Value;

            if (currentLineWidth + action.Length > lineLimit)
            {
                cursorPosY++;
                Console.SetCursorPosition(0, cursorPosY);
                currentLineWidth = 0;
            }

            Console.Write(action);
            currentLineWidth += action.Length;
        }
    }

    private void ClearPreviousInstructions()
    {
        int cursorPosY = _startWritingY;
        while (cursorPosY < Console.WindowHeight)
        {
            Console.SetCursorPosition(0, cursorPosY);
            Console.Write(new string(' ', Map.Width));
            cursorPosY++;
        }
    }
}