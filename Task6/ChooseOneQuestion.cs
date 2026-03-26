using System;


namespace Task6
{
	public class ChooseOneQuestion : Question
	{
		
		 string[] _choices;       
		 int _correctChoice;  

		
		public ChooseOneQuestion(string header, int marks, QuestionLevel level,
								 string[] choices, int correctChoice)
			: base(header, marks, level)
		{
			_choices = choices;
			_correctChoice = correctChoice;
			Type = QuestionType.ChooseOne;
		}

		
		public override void Display(int questionNumber)
		{
			PrintHeader(questionNumber);
			for (int i = 0; i < _choices.Length; i++)
				Console.WriteLine($"     {i + 1}. {_choices[i]}");
		}

		
		public override int CheckAnswer()
		{
			Console.Write($"  Your answer (1-{_choices.Length}): ");
			string input = Console.ReadLine()?.Trim() ?? "";

			if (!int.TryParse(input, out int choice) || choice < 1 || choice > _choices.Length)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine("  Invalid input — answer treated as incorrect.");
				Console.ResetColor();
				return 0;
			}

			if (choice == _correctChoice)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine($"  ✔  Correct! +{Marks} mark(s)");
				Console.ResetColor();
				return Marks;
			}

			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine($"  ✘  Wrong! Correct answer: {_correctChoice}. {_choices[_correctChoice - 1]}");
			Console.ResetColor();
			return 0;
		}
	}
}
