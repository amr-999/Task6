using System;
using System.Collections.Generic;


namespace Task6
{
	public class MultipleChoiceQuestion : Question
	{
		
		 string[] _choices;        
		 List<int> _correctAnswers; 

		
		public MultipleChoiceQuestion(string header, int marks, QuestionLevel level,
									  string[] choices, List<int> correctAnswers)
			: base(header, marks, level)
		{
			_choices = choices;
			_correctAnswers = correctAnswers;
			Type = QuestionType.MultipleChoice;
		}

		
		public override void Display(int questionNumber)
		{
			PrintHeader(questionNumber);
			Console.WriteLine("  (Select all correct answers separated by commas, e.g. 1,3)");
			for (int i = 0; i < _choices.Length; i++)
				Console.WriteLine($"     {i + 1}. {_choices[i]}");
		}

		
		public override int CheckAnswer()
		{
			Console.Write($"  Your answers (comma-separated 1-{_choices.Length}): ");
			string raw = Console.ReadLine()?.Trim() ?? "";

			List<int> studentAnswers = ParseAnswers(raw);

			if (studentAnswers.Count == 0)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine("  Invalid input — answer treated as incorrect.");
				Console.ResetColor();
				return 0;
			}

			
			studentAnswers.Sort();
			_correctAnswers.Sort();

			bool allMatch = studentAnswers.Count == _correctAnswers.Count;
			if (allMatch)
			{
				for (int i = 0; i < studentAnswers.Count; i++)
				{
					if (studentAnswers[i] != _correctAnswers[i])
					{
						allMatch = false;
						break;
					}
				}
			}

			if (allMatch)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine($"  ✔  Correct! +{Marks} mark(s)");
				Console.ResetColor();
				return Marks;
			}

			Console.ForegroundColor = ConsoleColor.Red;
			Console.Write("  ✘  Wrong! Correct answers: ");
			for (int i = 0; i < _correctAnswers.Count; i++)
			{
				if (i > 0) Console.Write(", ");
				Console.Write($"{_correctAnswers[i]}. {_choices[_correctAnswers[i] - 1]}");
			}
			Console.WriteLine();
			Console.ResetColor();
			return 0;
		}

		
		 List<int> ParseAnswers(string raw)
		{
			List<int> result = new List<int>();
			string[] parts = raw.Split(',');

			foreach (string part in parts)
			{
				string trimmed = part.Trim();
				if (int.TryParse(trimmed, out int val) && val >= 1 && val <= _choices.Length)
				{
					if (!result.Contains(val))
						result.Add(val);
				}
				else
				{
					return new List<int>(); 
				}
			}
			return result;
		}
	}
}