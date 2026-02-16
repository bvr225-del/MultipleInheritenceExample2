using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultipleInheritenceExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {//HERE OBJECT IS CREATED FOR CHILD CLASS ONLY.THAT OBJECT WE ARE STORING INTO INTERFACE REFRENCE VARIABLE.
         //FOR INTERFACE WE CAN'T CREATE DIRECT OBJECT. FOR INTERFACE WE CAN CREATE REFERENCE VARIABLENAME AND
         //WE CAN ASSIGN THE NORMAL CLASS OBJECT.
            INokia1 objinokia1 = new Nokia1100();
            objinokia1.calling();
            objinokia1.receiving();
            objinokia1.endcall();
            objinokia1.sendmessage();

            objinokia1 = new NokiaAsha();
            objinokia1.calling();
            objinokia1.receiving();
            objinokia1.endcall();
            objinokia1.sendmessage();
            objinokia1 = null;//IF YOU ASSIGN THE DATA TO OBJECTNAME  MEANS,TO DESTORY THE MEMEORY OF OBJECT.
            INokia2 objinokia2 = new NokiaAsha();
            objinokia2.Bluetooth();
            objinokia2.Wifi();
            objinokia2 = null;//iF YOU ASSIGN THE DATA TO OBJECTNAME  MEANS,TO DESTORY THE MEMEORY OF OBJECT.

            //CALLING THE VIDEO CLASS METHOD BY USING CREATE OBJECT FOR CHILD CLASS AND BY USING OBJECT WE CAN ACCESS.
            NokiaAsha objinokiaasha = new NokiaAsha();
            objinokiaasha.VideoCalling();
            //==================(OR)//SECOND WAY CALLING METHODS BY USING CREATE DIRECT OBJECT OF THE CHILD CLASS====================
            //Create the object for child classes and we can access those methods.
            Nokia1100 nokia1100Obj = new Nokia1100();
            nokia1100Obj.calling();
            nokia1100Obj.endcall();
            nokia1100Obj.sendmessage();
            nokia1100Obj.receiving();


            NokiaAsha nokiaAshaObj = new NokiaAsha();
            nokiaAshaObj.VideoCalling();
            nokiaAshaObj.endcall();
            nokiaAshaObj.sendmessage();
            nokiaAshaObj.receiving();
            nokiaAshaObj.Wifi();
            nokiaAshaObj.Bluetooth();
            Console.ReadLine(); 

        }
    }
}
/*
 * output:
 * i am calling from Nokia1100
i am call receiving from Nokia1100
i am call end from Nokia1100
i am send messages from Nokia1100
i am calling from NokiaAsha
i am messages receiving from NokiaAsha
i am endcall from NokiaAsha
i am messages send from NokiaAsha
i am bluetooth used NokiaAsha
i am wifi used to NokiaAsha
i am videocalling from NokiaAsha
i am calling from Nokia1100
i am call end from Nokia1100
i am send messages from Nokia1100
i am call receiving from Nokia1100
i am videocalling from NokiaAsha
i am endcall from NokiaAsha
i am messages send from NokiaAsha
i am messages receiving from NokiaAsha
i am wifi used to NokiaAsha
i am bluetooth used NokiaAsha
*/