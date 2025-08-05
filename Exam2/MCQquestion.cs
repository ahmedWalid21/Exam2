using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class MCQquestion:Question
    {
        public MCQquestion(string header, string body, int mark): base(header, body, mark) 
        { 
        }

        public override void Show()
        {
            Console.WriteLine($"Header: {HeaderOfquestion}");
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine($"Body:{Body}");
            foreach (Answer answer in AnswerList)
                Console.WriteLine(answer);
        }

    }
}
