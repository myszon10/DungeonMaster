namespace GameBeta.Controller.Input_Handling;

public static class InputReader
{
    public static char ReadCommandKey() => Console.ReadKey(true).KeyChar;
    public static int ReadSelection(int maxValue)
    {
        do
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            int selection;
            if (char.IsDigit(keyInfo.KeyChar) && (selection = keyInfo.KeyChar - '0') <= maxValue)
            {
                return selection;
            }
        } while (true);
    }
    public static void ReadAnyKey() => Console.ReadKey(true);
}