using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class TrueOrFalseQuestion:Question
    {
        public TrueOrFalseQuestion(string header, string body, int mark)
           : base(header, body, mark) { }

        public override void Show()
        {
            Console.WriteLine($"Header: {HeaderOfquestion} ");
            
            Console.WriteLine($"body:{Body}");
            Console.WriteLine($"Mark:{Mark}");
            Console.WriteLine("1: True / 2: False");
        }

    }
}
