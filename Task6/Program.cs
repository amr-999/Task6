using System;

namespace Task6
{
	class Program
	{
		static void Main(string[] args)
		{
			
			QuestionBank bank = new QuestionBank();
			DoctorMode doctorMode = new DoctorMode(bank);
			StudentMode studentMode = new StudentMode(bank);

			bool running = true;

			while (running)
			{
				ConsoleHelper.PrintMainMenu();
				string input = Console.ReadLine()?.Trim() ?? "";

				switch (input)
				{
					case "1":
						doctorMode.Run();
						break;

					case "2":
						studentMode.Run();
						break;

					case "3":
						running = false;
						Console.ForegroundColor = ConsoleColor.DarkCyan;
						Console.WriteLine("\n  Goodbye! Exam system closed.\n");
						Console.ResetColor();
						break;

					default:
						Console.ForegroundColor = ConsoleColor.Red;
						Console.WriteLine("\n  Invalid choice. Please enter 1, 2, or 3.");
						Console.ResetColor();
						ConsoleHelper.PauseAndReturn();
						break;
				}
			}
		}
	}
}

