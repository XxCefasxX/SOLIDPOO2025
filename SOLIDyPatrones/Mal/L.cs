using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDyPatrones.Mal
{
    public class Rectangle
    {
        public virtual int Width { get; set; }
        public virtual int Height { get; set; }

        public int Area => Width * Height;
    }

    public class Square : Rectangle
    {
        public override int Width
        {
            set { base.Width = value; base.Height = value; }
        }

        public override int Height
        {
            set { base.Height = value; base.Width = value; }
        }
}
    class DemoL
    {
        void demo()
        {
            // Problema: Esto rompe la expectativa
            Rectangle rect = new Square();
            rect.Width = 5;
            rect.Height = 10;
            Console.WriteLine(rect.Area); // ¿50 o 100? ¡Inconsistente!
            //L- Bien
        }
    }
}
