using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLibrary
{
    public class Rhombus : GeometricFigure
    {
        public double MajorDiagonal { get; set; }
        public double MinorDiagonal { get; set; }
        public double Side { get; set; }

        public Rhombus(string name, double majorDiagonal, double minorDiagonal, double side)
            : base(name)
        {
            MajorDiagonal = majorDiagonal;
            MinorDiagonal = minorDiagonal;
            Side = side;
        }

        public override double CalculateArea()
        {
            return (MajorDiagonal * MinorDiagonal) / 2;
        }

        public override double CalculatePerimeter()
        {
            return 4 * Side;
        }
    }
}