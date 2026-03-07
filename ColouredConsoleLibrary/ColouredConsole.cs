namespace ColouredConsoleLibrary;

public static class ColouredConsole
{
    public static string Prompt(string question)
    {
        Console.Write(question);
        Console.ForegroundColor = ConsoleColor.Cyan;
        string response = Console.ReadLine();
        Console.ResetColor();
        return response;
    }

    public static void WriteLine(string text, ConsoleColor colour)
    {
        Console.ForegroundColor = colour;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void Write(string text, ConsoleColor colour)
    {
        Console.ForegroundColor = colour;
        Console.Write(text);
        Console.ResetColor();
    }
}