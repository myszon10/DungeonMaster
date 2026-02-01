using System.Text;
using GameBeta.Model.Entities;
using GameBeta.Model.Fighting;
using GameBeta.Model.Fighting.Visitors;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;
using GameBeta.View.Printing_Functions;

namespace GameBeta.View.Rendering;

public class CombatRenderer(Player player)
{
    // ║ ╟ ═ ╢ ╚ ╔ ╗ ╝ ─
    public static int MaxFrameWidth = 47;
    private static readonly int MaxEnemyWidth = 45;
    private IEnemy _enemy;
    
    private int _enemyMaxHealth;
    private int _enemyHealth;

    private int _cursorStartX = Console.WindowWidth - MaxEnemyWidth;
    private int _consoleCursorY;
    
    private List<string> _enemyGraphic = new List<string>();

    private bool _firstRender = true; // At first render we render everything, then only refresh the health bar

    private int _maxFrameHeight = 0;

    private void LoadGraphic(IEnemy enemy)
    {
        try
        {
            string fileName = enemy.GetFileName();
            string relativePath = Path.Combine("..", "..", "..", "Model", "Entities", "Graphics", fileName);
            string fullPath = Path.GetFullPath(relativePath);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Enemy graphic file not found", fullPath);

            foreach (var line in File.ReadLines(fullPath))
                _enemyGraphic.Add(line);
        }
        catch (Exception ex)
        {
            _enemyGraphic.Add($"[Error loading graphic: {ex.Message}]");
        }
    }
    private void RenderEnemyHealthBar()
    {
        _enemyMaxHealth = _enemy.GetMaxHealth();
        _enemyHealth = _enemy.GetHealth();
        double healthPercentage = (double)_enemyHealth / _enemyMaxHealth;
        
        StringBuilder healthBar = new StringBuilder();
        healthBar.Append('\u2551');
        healthBar.Append('[');
        int barSpaces = MaxEnemyWidth - 10;
        int filledLength = (int)(barSpaces * healthPercentage);
        healthBar.Append(new string('#', filledLength));
        healthBar.Append(new string('-', barSpaces - filledLength));
        healthBar.Append(']');
        healthBar.Append($" HP: {_enemyHealth}");
        healthBar.Append(new string(' ', Console.WindowWidth - _cursorStartX - MaxEnemyWidth - 1));
        
        Console.Write(healthBar);
        Console.SetCursorPosition(Console.WindowWidth - 1, _consoleCursorY);
        Console.Write('\u2551');
        
        Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
    }

    private void RenderEnemyGraphic(IEnemy enemy)
    {
        _enemyGraphic.Clear();
        LoadGraphic(_enemy); // Graphic size: 45

        Console.Write('\u255f' + new String('\u2500', MaxEnemyWidth) + '\u2562');
        Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
        
        foreach(var line in _enemyGraphic)
        {
            Console.Write('\u2551');
            
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            ColorPrinter.Print(line, ConsoleColor.DarkGreen);
            Console.ResetColor();
            
            Console.SetCursorPosition(Console.WindowWidth - 1, _consoleCursorY);
            Console.Write('\u2551');
            Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
        }
        Console.Write('\u255f' + new String('\u2500', MaxEnemyWidth) + '\u2562');
        Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
    }
    
    private void RenderAttack(string attackName, int attackDmg, int attackDef, int ind)
    {
        string receivedDmg = attackDef <= 0 ? $"{attackDef}" : $"-{attackDef}";
        Console.Write($"\u2551 {ind}. {attackName} ({attackDmg} Dmg, {receivedDmg} HP)");
        Console.SetCursorPosition(Console.WindowWidth - 1, _consoleCursorY);
        Console.Write('\u2551');
        Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
    }
    private void RenderAvailableAttacks(IEnemy enemy)
    {
        NormalAttackVisitor normal = new NormalAttackVisitor(player);
        HiddenAttackVisitor hidden = new HiddenAttackVisitor(player);
        MagicAttackVisitor magic = new MagicAttackVisitor(player);
        CombatManager manager = new CombatManager();
        
        (int normalDmg, int normalDef) = manager.FindFightStats(player, enemy, normal);
        (int hiddenDmg, int hiddenDef) = manager.FindFightStats(player, enemy, hidden);
        (int magicDmg, int magicDef) = manager.FindFightStats(player, enemy, magic);
        
        Console.Write("\u2551 Available attacks: ");
        Console.SetCursorPosition(Console.WindowWidth - 1, _consoleCursorY);
        Console.Write('\u2551');
        Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
        
        RenderAttack("Normal", normalDmg, normalDef, 1);
        RenderAttack("Hidden", hiddenDmg, hiddenDef, 2);
        RenderAttack("Magic", magicDmg, magicDef, 3);
        
        Console.Write("\u2551 How would you like to attack? (1-3)");
        Console.SetCursorPosition(Console.WindowWidth - 1, _consoleCursorY);
        Console.Write('\u2551');
        Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);

        _maxFrameHeight = _consoleCursorY;
    }
    public void RenderBattle()
    {
        try
        {
            _cursorStartX = Console.WindowWidth - MaxEnemyWidth - 2;
            _enemy = player.GetNearbyEnemy()!;

            _consoleCursorY = 0;
            Console.SetCursorPosition(_cursorStartX, _consoleCursorY);

            if (_firstRender)
            {
                // Top of the frame
                Console.Write("\u2554" + new String('\u2550', MaxEnemyWidth) + "\u2557");
                Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);

                RenderEnemyHealthBar();
                RenderEnemyGraphic(_enemy);
                RenderAvailableAttacks(_enemy);

                // Bottom of the frame
                Console.Write('\u255a' + new String('\u2550', MaxEnemyWidth) + '\u255d');
                Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
                _firstRender = false;
            }
            else
            {
                // Top of the frame
                Console.Write("\u2554" + new String('\u2550', MaxEnemyWidth) + "\u2557");
                Console.SetCursorPosition(_cursorStartX, ++_consoleCursorY);
                RenderEnemyHealthBar();
            }
        }
        catch (Exception ex)
        {
            Console.SetCursorPosition(0, Map.Height + 5);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Rendering error: {ex.Message}");
            Console.ResetColor();
        }
    }

    public void ClearBattleFrame()
    {
        _cursorStartX = Console.WindowWidth - MaxEnemyWidth - 2;
        for (int i = 0; i <= _maxFrameHeight; i++)
        {
            Console.SetCursorPosition(_cursorStartX, i);
            Console.Write(new string(' ', MaxFrameWidth));
        }

        _firstRender = true;
    }
}