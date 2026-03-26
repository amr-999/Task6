using System;

namespace Task6
{
	
	public static class ConsoleHelper
	{
		public static void PrintTitle(string title)
		{
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.DarkCyan;
			Console.WriteLine("\n  ╔══════════════════════════════════════════╗");
			Console.WriteLine($"  ║  {title,-42}║");
			Console.WriteLine("  ╚══════════════════════════════════════════╝");
			Console.ResetColor();
		}

		public static void PrintMainMenu()
		{
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.DarkCyan;
			Console.WriteLine(@"
  ╔══════════════════════════════════════════╗
  ║       EXAMINATION SYSTEM  v1.0           ║
  ╠══════════════════════════════════════════╣
  ║   1.  Doctor Mode                        ║
  ║   2.  Student Mode                       ║
  ║   3.  Exit                               ║
  ╚══════════════════════════════════════════╝");
			Console.ResetColor();
			Console.Write("\n  Select an option (1-3): ");
		}

		public static void PauseAndReturn()
		{
			Console.ForegroundColor = ConsoleColor.DarkGray;
			Console.WriteLine("\n  Press any key to return to the Main Menu...");
			Console.ResetColor();
			Console.ReadKey(true);
		}
	}
}
