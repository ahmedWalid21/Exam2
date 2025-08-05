using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{

    internal class PracticalExam:Exam
    {
        public PracticalExam(int time, int numQuestions) : base(time, numQuestions)
        {
        }

        public override void ShowExam()
        {
            for (int i = 0; i < Questions.Length; i++)
            {
                Question q = Questions[i];
                q.Show();

                Console.Write("Enter your answer ID: ");
                string input = Console.ReadLine();

                Console.WriteLine($"Correct Answer: {q.RightAnswer?.AnswerText ?? "Not valid"}");
            }
        }

    }
}
