using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLibrary
{
    public class Trapeze : GeometricFigure
    {
        public double SideA { get; set; }  
        public double BaseB { get; set; }  
        public double SideC { get; set; }  
        public double BaseD { get; set; }  
        public double Height { get; set; } 

        public Trapeze(string name, double sideA, double baseB, double sideC, double baseD, double height)
            : base(name)
        {
            SideA = sideA;
            BaseB = baseB;
            SideC = sideC;
            BaseD = baseD;
            Height = height;
        }

        public override double CalculateArea()
        {
            return (BaseB + BaseD) * Height / 2;
        }

        public override double CalculatePerimeter()
        {
            return SideA + BaseB + SideC + BaseD;
        }
    }
}