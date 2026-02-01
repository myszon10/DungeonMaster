using GameBeta.View.Menu;

namespace GameBeta.Menu;

public class MenuController(MenuRenderer menuRenderer)
{
    private int _selectedOption = 0;
    private const int _maxOptions = 3;
    public string? selectedGameType = null;
    
    private void HandleMoveUp()
    {
        _selectedOption--;
        if(_selectedOption < 0)
            _selectedOption = _maxOptions;
        
        menuRenderer.RenderOptions(_selectedOption);
    }
    
    private void HandleMoveDown()
    {
        _selectedOption++;
        if(_selectedOption > _maxOptions)
            _selectedOption = 0;
        
        menuRenderer.RenderOptions(_selectedOption);
    }
    
    private void HandleSelect()
    {
        selectedGameType = null;
        switch (_selectedOption)
        {
            case 0:
                selectedGameType = "singleplayer";
                break;
            case 1:
                selectedGameType = "multiplayer";
                break;
            case 2:
                menuRenderer.RenderIntroMessages();
                Console.ReadKey(true);
                menuRenderer.RenderAll(2);
                HandleMenuSelection();
                break;
            case 3:
                Environment.Exit(0);
                break;
        }
    }
    
    public void HandleMenuSelection()
    {
        while (selectedGameType == null)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            while (keyInfo.Key != ConsoleKey.Enter)
            {
                if (keyInfo.Key is ConsoleKey.DownArrow or ConsoleKey.S)
                    HandleMoveDown();
                else if (keyInfo.Key is ConsoleKey.UpArrow or ConsoleKey.W)
                    HandleMoveUp();

                keyInfo = Console.ReadKey(true);
            }

            HandleSelect();
        }
    }
}