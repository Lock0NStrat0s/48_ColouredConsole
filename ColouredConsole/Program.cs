namespace ColouredConsole;

class Program
{
    static void Main(string[] args)
    {
        string response = ColouredConsoleLibrary.ColouredConsole.Prompt("who is you?");
        ColouredConsoleLibrary.ColouredConsole.WriteLine(response, ConsoleColor.DarkRed);
    }
}