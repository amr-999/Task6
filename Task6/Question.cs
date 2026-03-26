using System;

namespace Task6
{
	public abstract class Question
	{
		
		public string Header { get; set; }
		public int Marks { get; set; }
		public QuestionLevel Level { get; set; }
		public QuestionType Type { get; protected set; }

		
		protected Question(string header, int marks, QuestionLevel level)
		{
			Header = header;
			Marks = marks;
			Level = level;
		}

		
		
		public abstract void Display(int questionNumber);

		
		public abstract int CheckAnswer();

		
		protected void PrintHeader(int questionNumber)
		{
			Console.ForegroundColor = ConsoleColor.Cyan;
			Console.WriteLine($"\n  Q{questionNumber}) [{Level}]  {Header}  [{Marks} mark(s)]");
			Console.ResetColor();
		}
	}
}
