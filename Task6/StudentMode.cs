using System;
using System.Collections.Generic;


namespace Task6
{
	public class StudentMode
	{
		 readonly QuestionBank _bank;

		public StudentMode(QuestionBank bank)
		{
			_bank = bank;
		}

		
		public void Run()
		{
			ConsoleHelper.PrintTitle("STUDENT MODE — Take Exam");

			if (_bank.IsEmpty)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("  No questions in the bank yet. Please ask the Doctor to add questions first.");
				Console.ResetColor();
				ConsoleHelper.PauseAndReturn();
				return;
			}

			
			Console.WriteLine("\n  Exam Type:");
			Console.WriteLine("    1. Practical Exam (half the questions)");
			Console.WriteLine("    2. Final Exam    (all questions)");
			int examChoice = ReadInt("  Select exam type (1-2): ", 1, 2);
			ExamType examType = examChoice == 1 ? ExamType.Practical : ExamType.Final;

			
			Console.WriteLine("\n  Difficulty Level:");
			Console.WriteLine("    1. Easy");
			Console.WriteLine("    2. Medium");
			Console.WriteLine("    3. Hard");
			int levelChoice = ReadInt("  Select level (1-3): ", 1, 3);
			QuestionLevel level;
			switch (levelChoice)
			{
				case 1: level = QuestionLevel.Easy; break;
				case 2: level = QuestionLevel.Medium; break;
				default: level = QuestionLevel.Hard; break;
			}

			
			List<Question> allForLevel = _bank.GetByLevel(level);

			if (allForLevel.Count == 0)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine($"\n  No {level} questions found in the bank.");
				Console.ResetColor();
				ConsoleHelper.PauseAndReturn();
				return;
			}

			
			List<Question> examQuestions = SelectQuestions(allForLevel, examType);

			
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine($"\n  Starting {examType} Exam — Level: {level}");
			Console.WriteLine($"  Number of questions: {examQuestions.Count}");
			Console.ResetColor();
			Console.WriteLine("  ─────────────────────────────────────────────\n");

			int totalMarks = 0;
			int earnedMarks = 0;

			for (int i = 0; i < examQuestions.Count; i++)
			{
				Question q = examQuestions[i];
				q.Display(i + 1);
				earnedMarks += q.CheckAnswer();
				totalMarks += q.Marks;
			}

			
			ShowResult(earnedMarks, totalMarks);
			ConsoleHelper.PauseAndReturn();
		}

		
		 List<Question> SelectQuestions(List<Question> source, ExamType examType)
		{
			if (examType == ExamType.Final)
				return source;

			List<Question> half = new List<Question>();
			int halfCount = source.Count / 2;
			if (halfCount == 0) halfCount = 1; 

			for (int i = 0; i < halfCount; i++)
				half.Add(source[i]);

			return half;
		}

		 void ShowResult(int earned, int total)
		{
			Console.WriteLine("\n  ═════════════════════════════════════════════");
			Console.ForegroundColor = ConsoleColor.Cyan;
			Console.WriteLine($"  Your Result: {earned} / {total}");

			double percentage = total > 0 ? (double)earned / total * 100 : 0;
			if (percentage >= 85)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("  Grade: Excellent 🏆");
			}
			else if (percentage >= 70)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("  Grade: Very Good");
			}
			else if (percentage >= 55)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine("  Grade: Good");
			}
			else if (percentage >= 45)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine("  Grade: Pass");
			}
			else
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("  Grade: Fail");
			}
			Console.ResetColor();
			Console.WriteLine("  ═════════════════════════════════════════════");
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