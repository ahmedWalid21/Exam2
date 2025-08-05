using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam SubjectExam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam()
        {
            int type;
            do
            {
                Console.Write("Enter type (1 : Final, 2 : Practical): ");
            } while (!int.TryParse(Console.ReadLine(), out type) || (type != 1 && type != 2));

            int numQ;
            do
            {
                Console.Write("Enter number of questions : ");
            } while (!int.TryParse(Console.ReadLine(), out numQ) || numQ <= 0);

            int time;
            do
            {
                Console.Write("Enter exam Time : ");
            } while (!int.TryParse(Console.ReadLine(), out time) || time <= 0);

            if (type == 1)
            {
                SubjectExam = new FinalExam(time,numQ);
            }
            if(type == 2)
            {
                SubjectExam = new PracticalExam(time, numQ);

            }
            for (int i = 0; i < numQ; i++)
            {
                Console.WriteLine("Creating Question : " );

                int qType;
                do
                {
                    Console.Write("Enter  type (1 : MCQ / 2 : True/False): ");
                } while (!int.TryParse(Console.ReadLine(), out qType) || (qType != 1 && qType != 2));

                Console.Write("Header: ");
                string header = Console.ReadLine();

                Console.Write("Body: ");
                string body = Console.ReadLine();

                int mark;
                do
                {
                    Console.Write("Mark : ");
                } while (!int.TryParse(Console.ReadLine(), out mark) || mark <= 0);

                Question q;
                if (qType == 1)
                {
                    q = new MCQquestion(header, body, mark);
                    q.AnswerList = new Answer[3];
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write($"Enter answer {j + 1}: ");
                        string AnswerText = Console.ReadLine();
                        q.AnswerList[j] = new Answer(j + 1, AnswerText);
                    }
                }
                else
                {
                    q = new TrueOrFalseQuestion(header, body, mark);
                    q.AnswerList = new Answer[2];
                    q.AnswerList[0] = new Answer(1, "True");
                    q.AnswerList[1] = new Answer(2, "False");
                }

                int rightId;
                bool IsValidId = false;
                do
                {
                    Console.Write("Enter correct answer ID: ");
                    if (int.TryParse(Console.ReadLine(), out rightId))
                    {
                        foreach (Answer ans in q.AnswerList)
                        {
                            if (ans.AnswerId == rightId)
                            {
                                q.RightAnswer = ans;
                                IsValidId = true;
                                break;
                            }
                        }
                    }
                    if (!IsValidId)
                        Console.WriteLine("Invalid answer ");
                } while (!IsValidId);

                SubjectExam.Questions[i] = q;
            }
        }

    }
}
