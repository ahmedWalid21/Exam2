using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer(int id, string text)
        {
            this.AnswerId = id;
            this.AnswerText = text;
        }

        public override string ToString()
        {
            return $"{AnswerId}: {AnswerText}";
        }

    }
}
