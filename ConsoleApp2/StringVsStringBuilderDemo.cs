using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ConsoleApp2
{
    public class StringVsStringBuilderDemo
    {
        public void Run()
        {
            int loopCount = 50000;

            string s = string.Empty;
            Stopwatch sw = new Stopwatch();

            sw.Start();
            for (int i = 0; i < loopCount; i++)
            {
                s += "a";
            }
            sw.Stop();
            Console.WriteLine($"Time taken: {sw.ElapsedMilliseconds} ms");

            sw.Reset();
            sw.Start();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < loopCount; i++)
            {
                sb.Append("a");
            }
            sw.Stop();
            Console.WriteLine($"Time taken: {sw.ElapsedMilliseconds} ms");
        }
    }
}
