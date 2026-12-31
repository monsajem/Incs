using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Monsajem_Incs.Serialization.Runtime;
using Monsajem_Incs.TimeingTester;
using System.Buffers;

namespace _test
{
    public class q
    {
        public object sQ ="aaa";
        public Delegate a;
        public q q1;
        public IEnumerable<string> str = new string[] { "a", "b" };
        public string[] str2 = new string[] { "a", "b" };
        public byte[] Bytes = new byte[] {25,234,22};
        public int q2;
        public int q3;
    }

    class Program   
    {
        static void Main(string[] args)
        {

            var UC = new Monsajem_Incs.Collection.UnsafeCollector<byte>();

            UC.WriteByte(1);
            UC.Write(new byte[] { 2, 3});
            UC.WriteByte(4);
            UC.Write(new byte[] { 5, 6, 7 });

            var UC_Res = UC.ToArray();

            object obj = 12;
            var D = obj.SerializeRuntime();

            q q1 = MakeQ();


            var Sa = q1.SerializeRuntime((c)=>
            {
                //if (c == typeof(string))
                //    throw new Exception();
            });

            var Da = Sa.DeserializeRuntime(q1);

            var Len = 1000000;

            var STime =
            Timing.run(() =>
            {
                for (int i = 0; i < Len; i++)
                {
                    Sa = q1.SerializeRuntime();
                }
            });

            var DTime =
            Timing.run(() =>
            {
                for (int i = 0; i < Len; i++)
                {
                    Da = Sa.DeserializeRuntime<q>();
                }
            });

            Console.WriteLine("S Time: " + STime.ToString());
            Console.WriteLine("D Time: " + DTime.ToString());
            Console.ReadKey();
        }

        public static q MakeQ()
        {
            string gt = "aasa";
            q q1 = new q();
            //q1.a = (Func<string>)(() => q1.ToString() + gt.ToString());
            q1.q1 = q1;
            q1.a = (Action)(() => Console.WriteLine(gt+"aas"));
            return q1;
        }
    }
}
