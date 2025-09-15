using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLibrary
{
    public class Triangle : GeometricFigure
    {
        public double SideA { get; set; }  // lado A
        public double SideB { get; set; }  
        public double SideC { get; set; }  
        public double Base { get; set; }   
        public double Height { get; set; } 

        public Triangle(string name, double sideA, double sideB, double sideC, double baseLength, double height)
            : base(name)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
            Base = baseLength;
            Height = height;
        }

        public override double CalculateArea()
        {
            return (Base * Height) / 2;
        }

        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }
    }
}