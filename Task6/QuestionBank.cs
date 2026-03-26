using System;
using System.Collections.Generic;


namespace Task6
{
	
	public class QuestionBank
	{
		 List<Question> _questions = new List<Question>();

		
		public void Add(Question q) => _questions.Add(q);

		public int TotalCount => _questions.Count;

		
		public List<Question> GetByLevel(QuestionLevel level)
		{
			List<Question> result = new List<Question>();
			foreach (Question q in _questions)
			{
				if (q.Level == level)
					result.Add(q);
			}
			return result;
		}

		public bool IsEmpty => _questions.Count == 0;
	}
}