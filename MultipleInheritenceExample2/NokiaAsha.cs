using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultipleInheritenceExample2
{
    internal class NokiaAsha:INokia1,INokia2
    {
        public void Bluetooth()
        {
            Console.WriteLine("i am bluetooth used NokiaAsha");
        }

        public void calling()
        {
            Console.WriteLine("i am calling from NokiaAsha");
        }

        public void endcall()
        {
            Console.WriteLine("i am endcall from NokiaAsha");
        }

        public void receiving()
        {
            Console.WriteLine("i am messages receiving from NokiaAsha");
        }

        public void sendmessage()
        {
            Console.WriteLine("i am messages send from NokiaAsha");
        }

        public void VideoCalling()
        { 
           Console.WriteLine("i am videocalling from NokiaAsha");
        }

        public void Wifi()
        {
            Console.WriteLine("i am wifi used to NokiaAsha");
        }
    }
}
