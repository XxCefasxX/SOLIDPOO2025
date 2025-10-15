using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDyPatrones.Bien
{
    public interface IHuman
    {
        void Eat();
        void Sleep();
    }

    public interface IWorkable
    {
        void Work();
    }

    public interface IProgrammer : IWorkable
    {
        void Code();
        void Test();
    }

    public interface IDesigner : IWorkable
    {
        void Design();
    }

    public class Programmer : IHuman, IProgrammer
    {
        public void Eat() => Console.WriteLine("Eating...");
        public void Sleep() => Console.WriteLine("Sleeping...");
        public void Work() => Console.WriteLine("Working...");
        public void Code() => Console.WriteLine("Coding...");
        public void Test() => Console.WriteLine("Testing...");
    }

    public class Designer : IHuman, IDesigner
    {
        public void Eat() => Console.WriteLine("Eating...");
        public void Sleep() => Console.WriteLine("Sleeping...");
        public void Work() => Console.WriteLine("Working...");
        public void Design() => Console.WriteLine("Designing...");
    }
}
