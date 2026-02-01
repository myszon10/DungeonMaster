namespace GameBeta.View.Printing_Functions;

public static class ColorPrinter
{
    private static readonly Dictionary<char, string> ColorMap = new()
    {
        { 'r', "\u001b[31m" }, // Red
        { 'p', "\u001b[91m" }, // Pink
        { 'P', "\u001b[38;5;217m" }, // Light Pink
        { 'g', "\u001b[32m" }, // Green
        { 'b', "\u001b[34m" }, // Blue
        { 'y', "\u001b[33m" }, // Yellow
        { 'Y', "\u001b\u001b[38;5;220m" }, // Golden
        { 'm', "\u001b[35m" }, // Magenta
        { 'c', "\u001b[36m" }, // Cyan
        { 'w', "\u001b[37m" }, // White
    };

    public static void Print(string input, ConsoleColor? prevColor = null)
    {
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '#' && i + 2 <= input.Length && ColorMap.ContainsKey(input[i + 1]))
            {
                Console.Write(ColorMap[input[i + 1]] + input[i + 2] + "\u001b[0m");
                if(prevColor != null)
                    Console.ForegroundColor = prevColor.Value;
                i += 2;
            }
            else
            {
                Console.Write(input[i]);
            }
        }
    }
}