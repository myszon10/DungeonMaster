namespace GameBeta.View.Menu;

public class MenuRenderer
{
    private readonly List<string> _mainMenuGraphic;
    private int _cursorPosY = 0;
    private readonly List<string>? _introMessages;
    private MenuRenderer(List<string>? introMessages)
    {
        _mainMenuGraphic = new List<string>();
        _introMessages = introMessages;
    }
    
    private static MenuRenderer? _instance;
    
    // TODO change to List<string> introMessages
    public static MenuRenderer GetInstance(List<string>? introMessages = null) => _instance ??= new MenuRenderer(introMessages);
    private void LoadMainMenuGraphic()
    {
        string fileName = "Title.txt";
        string relativePath = Path.Combine("..", "..", "..", "Menu", fileName);
        string fullPath = Path.GetFullPath(relativePath);
        _mainMenuGraphic.Clear();
        
        if(!File.Exists(fullPath))
            throw new Exception("File not found: " + fullPath);
        else
        {
            foreach (var line in File.ReadLines(fullPath))
            {
                _mainMenuGraphic.Add(line);
            }
        }
    }
    private void RenderTitle()
    {
        LoadMainMenuGraphic();
        int writeStartX = (Console.WindowWidth - _mainMenuGraphic[0].Length) / 2;
        _cursorPosY = 5;
        
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        for (int i = 0; i < _mainMenuGraphic.Count; i++)
        {
            Console.SetCursorPosition(writeStartX, _cursorPosY + i);
            Console.Write(_mainMenuGraphic[i]);
        }
        _cursorPosY += _mainMenuGraphic.Count - 1;
        Console.ResetColor();
    }

    public void RenderOptions(int activeOption)
    {
        List<string> options = ["Single player", "Multiplayer", "Instructions", "Exit"];

        int optionCursorPosY = _cursorPosY + 7;
        for (int i = 0; i < options.Count; i++)
        {
            int optionCursorPosX = (Console.WindowWidth - options[i].Length) / 2 - 2; // -2 for "> " or "  " characters
            string option = $"  {options[i]}  ";
            if (i == activeOption)
            {
                option = $"> {options[i]} <";
            }
            Console.SetCursorPosition(optionCursorPosX, optionCursorPosY);
            Console.Write(option);
            optionCursorPosY += 2;
        }
    }

    public void RenderIntroMessages()
    {
        Console.SetCursorPosition(0, 0);
        Console.Clear();

        List<string> tmp = ["Ala", "ma", "kota"]; // TODO remove
        foreach (var line in tmp) // in _introMessages
        {
            Console.WriteLine(line);
        }
    }

    public void RenderAll(int activeOption = 0)
    {
        Console.Clear();
        RenderTitle();
        RenderOptions(activeOption);
    }
}