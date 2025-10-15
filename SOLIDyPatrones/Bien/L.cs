using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDyPatrones.Bien
{
    public abstract class Shape
    {
        public abstract int Area { get; }
    }

    public class Rectangle : Shape
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public override int Area => Width * Height;
    }

    public class Square : Shape
    {
        public int Side { get; set; }

        public override int Area => Side * Side;
    }
    class DemoL
    {
        void demo()
        {
            // Ahora son intercambiables correctamente
            List<Shape> shapes = new List<Shape>
            {
                new Rectangle { Width = 5, Height = 10 },
                new Square { Side = 5 }
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine(shape.Area); // Comportamiento predecible
            }
        }
    }

}
