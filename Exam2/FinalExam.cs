using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class FinalExam:Exam
    {
        public FinalExam(int time, int numQuestions) : base(time, numQuestions) { }

        public override void ShowExam()
        {
            int totalGrade = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                Question q = Questions[i];
                q.Show();

                Console.Write("Enter your answer ID: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int answerId) && q.RightAnswer != null)
                {
                    if (q.RightAnswer.AnswerId == answerId)
                    {
                        totalGrade += q.Mark;
                    }
                }
            }

            Console.WriteLine($"Your Grade: {totalGrade}");
        }

        private int GetTotalMarks()
        {
            int sum = 0;
            foreach (var q in Questions)
                sum += q.Mark;
            return sum;
        }
        }
    }
