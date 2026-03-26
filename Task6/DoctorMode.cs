using System;
using System.Collections.Generic;


namespace Task6
{
	public class DoctorMode
	{
		 readonly QuestionBank _bank;

		public DoctorMode(QuestionBank bank)
		{
			_bank = bank;
		}

		
		public void Run()
		{
			ConsoleHelper.PrintTitle("DOCTOR MODE — Question Bank");

			int count = ReadInt("  How many questions do you want to add? ", 1, 100);

			for (int i = 1; i <= count; i++)
			{
				Console.ForegroundColor = ConsoleColor.Magenta;
				Console.WriteLine($"\n  ── Question {i} of {count} ──────────────────────────");
				Console.ResetColor();

				QuestionType type = ReadQuestionType();
				QuestionLevel level = ReadLevel();
				string header = ReadNonEmpty("  Enter question header: ");
				int marks = ReadInt("  Enter marks for this question: ", 1, 1000);

				Question q = BuildQuestion(type, level, header, marks);
				_bank.Add(q);

				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("  ✔  Question added successfully.");
				Console.ResetColor();
			}

			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine($"\n  {count} question(s) added to the bank. Total: {_bank.TotalCount}");
			Console.ResetColor();
			ConsoleHelper.PauseAndReturn();
		}

		
		 Question BuildQuestion(QuestionType type, QuestionLevel level,
									   string header, int marks)
		{
			switch (type)
			{
				case QuestionType.TrueFalse:
					return BuildTrueFalse(header, marks, level);

				case QuestionType.ChooseOne:
					return BuildChooseOne(header, marks, level);

				case QuestionType.MultipleChoice:
					return BuildMultipleChoice(header, marks, level);

				default:
					throw new InvalidOperationException("Unknown question type.");
			}
		}

		
		 TrueFalseQuestion BuildTrueFalse(string header, int marks, QuestionLevel level)
		{
			Console.Write("  Correct answer (1 = True / 2 = False): ");
			string input = Console.ReadLine()?.Trim() ?? "";
			while (input != "1" && input != "2")
			{
				Console.Write("  Invalid — please enter 1 (True) or 2 (False): ");
				input = Console.ReadLine()?.Trim() ?? "";
			}
			return new TrueFalseQuestion(header, marks, level, input == "1");
		}

		
		 ChooseOneQuestion BuildChooseOne(string header, int marks, QuestionLevel level)
		{
			string[] choices = ReadFourChoices();
			int correct = ReadInt("  Enter correct choice number (1-4): ", 1, 4);
			return new ChooseOneQuestion(header, marks, level, choices, correct);
		}

		
		 MultipleChoiceQuestion BuildMultipleChoice(string header, int marks, QuestionLevel level)
		{
			string[] choices = ReadFourChoices();

			List<int> correctAnswers = new List<int>();
			bool valid = false;

			while (!valid)
			{
				Console.Write("  Enter correct answer numbers (comma-separated, e.g. 1,3): ");
				string raw = Console.ReadLine()?.Trim() ?? "";
				string[] parts = raw.Split(',');
				correctAnswers.Clear();
				valid = true;

				foreach (string part in parts)
				{
					if (int.TryParse(part.Trim(), out int v) && v >= 1 && v <= 4)
					{
						if (!correctAnswers.Contains(v))
							correctAnswers.Add(v);
					}
					else
					{
						Console.ForegroundColor = ConsoleColor.Red;
						Console.WriteLine("  Invalid input. Each value must be between 1 and 4.");
						Console.ResetColor();
						valid = false;
						break;
					}
				}
			}

			return new MultipleChoiceQuestion(header, marks, level, choices, correctAnswers);
		}

		
		 string[] ReadFourChoices()
		{
			string[] choices = new string[4];
			for (int i = 0; i < 4; i++)
				choices[i] = ReadNonEmpty($"  Enter choice {i + 1}: ");
			return choices;
		}

		 QuestionType ReadQuestionType()
		{
			Console.WriteLine("\n  Question Type:");
			Console.WriteLine("    1. True / False");
			Console.WriteLine("    2. Choose One");
			Console.WriteLine("    3. Multiple Choice");
			int choice = ReadInt("  Select type (1-3): ", 1, 3);
			switch (choice)
			{
				case 1: return QuestionType.TrueFalse;
				case 2: return QuestionType.ChooseOne;
				default: return QuestionType.MultipleChoice;
			}
		}

		 QuestionLevel ReadLevel()
		{
			Console.WriteLine("\n  Difficulty Level:");
			Console.WriteLine("    1. Easy");
			Console.WriteLine("    2. Medium");
			Console.WriteLine("    3. Hard");
			int choice = ReadInt("  Select level (1-3): ", 1, 3);
			switch (choice)
			{
				case 1: return QuestionLevel.Easy;
				case 2: return QuestionLevel.Medium;
				default: return QuestionLevel.Hard;
			}
		}

		 string ReadNonEmpty(string prompt)
		{
			string value = "";
			while (string.IsNullOrWhiteSpace(value))
			{
				Console.Write(prompt);
				value = Console.ReadLine() ?? "";
				if (string.IsNullOrWhiteSpace(value))
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine("  This field cannot be empty.");
					Console.ResetColor();
				}
			}
			return value.Trim();
		}

		 int ReadInt(string prompt, int min, int max)
		{
			int result;
			while (true)
			{
				Console.Write(prompt);
				string raw = Console.ReadLine()?.Trim() ?? "";
				if (int.TryParse(raw, out result) && result >= min && result <= max)
					return result;
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine($"  Please enter a number between {min} and {max}.");
				Console.ResetColor();
			}
		}
	}
}
