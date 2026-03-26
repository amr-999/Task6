using System;


namespace Task6
{
	public class TrueFalseQuestion : Question
	{
		
		bool _correctAnswer; 

		
		public TrueFalseQuestion(string header, int marks, QuestionLevel level, bool correctAnswer)
			: base(header, marks, level)
		{
			_correctAnswer = correctAnswer;
			Type = QuestionType.TrueFalse;
		}

		
		public override void Display(int questionNumber)
		{
			PrintHeader(questionNumber);
			Console.WriteLine("     1. True");
			Console.WriteLine("     2. False");
		}

		
		public override int CheckAnswer()
		{
			Console.Write("  Your answer (1 = True / 2 = False): ");
			string input = Console.ReadLine()?.Trim() ?? "";

			bool studentAnswer;
			if (input == "1")
				studentAnswer = true;
			else if (input == "2")
				studentAnswer = false;
			else
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine("  Invalid input — answer treated as incorrect.");
				Console.ResetColor();
				return 0;
			}

			if (studentAnswer == _correctAnswer)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine($"  ✔  Correct! +{Marks} mark(s)");
				Console.ResetColor();
				return Marks;
			}

			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine($"  ✘  Wrong! Correct answer: {(_correctAnswer ? "True" : "False")}");
			Console.ResetColor();
			return 0;
		}
	}
}
