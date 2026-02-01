using System.Text;
using GameBeta.Model.PlayerCode;
using GameBeta.Model.World;
using GameBeta.View.Printing_Functions;

namespace GameBeta.View.Rendering;

public class MapRenderer(Map map)
{
    private readonly StringBuilder _line = new StringBuilder();
    
    public void RenderMap(List<Player> players)
    {
        List<char> playerColors = ['r', 'm', 'y', 'g', 'b', 'Y', 'p', 'c', 'w'];
        List<(int, int)> playerPositions = new List<(int, int)>();
        foreach (var player in players)
        {
            playerPositions.Add((player.GetX(), player.GetY()));
        }
        _line.Clear();
        for (int y = 0; y < Map.Height; y++)
        {
            for (int x = 0; x < Map.Width; x++)
            {
                if (playerPositions.Contains((x, y)))
                {
                    int playerIndex = playerPositions.IndexOf((x, y));
                    _line.Append($"#{playerColors[playerIndex]}¶");
                    
                    continue;
                }

                _line.Append(map.GetTile(x, y).GetSymbol());
            }
            ColorPrinter.Print(_line.ToString());
            Console.WriteLine();
            _line.Clear();
        }
    }
}