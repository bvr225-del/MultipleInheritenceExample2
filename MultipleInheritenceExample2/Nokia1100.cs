using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultipleInheritenceExample2
{
    internal class Nokia1100 : INokia1
    {
        public void calling()
        {
            Console.WriteLine("i am calling from Nokia1100");
        }

        public void endcall()
        {
            Console.WriteLine("i am call end from Nokia1100");
        }

        public void receiving()
        {
            Console.WriteLine("i am call receiving from Nokia1100");
        }

        public void sendmessage()
        {
            Console.WriteLine("i am send messages from Nokia1100");
        }
    }
}
