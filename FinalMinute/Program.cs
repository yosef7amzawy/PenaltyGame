using System;
namespace FinalMinute;
internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (Array.Exists(args, a => a == "--self-test")) { GameTests.Run(); return; }
        using var game = new Game();
        game.Run();
    }
}
