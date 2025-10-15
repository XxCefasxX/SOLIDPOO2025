using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDyPatrones.Mal
{
    public interface IWorker
    {
        void Work();
        void Eat();
        void Sleep();
        void Code();
        void Design();
        void Test();
    }

    public class Programmer : IWorker
    {
        public void Work() => Console.WriteLine("Working...");
        public void Eat() => Console.WriteLine("Eating...");
        public void Sleep() => Console.WriteLine("Sleeping...");
        public void Code() => Console.WriteLine("Coding...");
        public void Design() => throw new NotImplementedException(); // ❌ No aplica
        public void Test() => Console.WriteLine("Testing...");
    }
}
