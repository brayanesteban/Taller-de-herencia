using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLibrary
{
    public class Parallelogram : GeometricFigure
    {
        public double Base { get; set; }
        public double Side { get; set; }
        public double Height { get; set; }

        public Parallelogram(string name, double side, double baseLength, double height)
            : base(name)
        {
            Base = baseLength;
            Side = side;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Base * Height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Base + Side);
        }
    }
}
