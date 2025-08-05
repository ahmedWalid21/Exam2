using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal abstract class Question
    {
        public string HeaderOfquestion { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        public Question(string header, string body, int mark)
        {
            HeaderOfquestion = header;
            Body = body;
            Mark = mark;
        }

        public abstract void Show();

    }
}
