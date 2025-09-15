using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLibrary
{
    public class Kite : GeometricFigure
    {

        public double SideA { get; set; }
        public double Diagonal1 { get; set; }
        public double Diagonal2 { get; set; }
        public double SideB { get; set; }

        public Kite(string name, double sideA, double diagonal1, double diagonal2, double sideB)
            : base(name)
        {
            SideA = sideA;
            Diagonal1 = diagonal1;
            Diagonal2 = diagonal2;
            SideB = sideB;
        }

        public override double CalculateArea()
        {
            return (Diagonal1 * Diagonal2) / 2.0;
        }

        public override double CalculatePerimeter()
        {
            return 2.0 * (SideA + SideB);
        }
    }
}