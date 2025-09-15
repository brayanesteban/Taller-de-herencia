using GeometryLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Rhombus : GeometricFigure
{
    public double D { get; set; }
    public double d { get; set; }
    public double Lado { get; set; }

    public Rhombus(string name, double D, double d, double lado) : base(name)
    {
        this.D = D;
        this.d = d;
        this.Lado = lado;
    }

    public override double CalculateArea()
    {
        return D * d;
    }

    public override double CalculatePerimeter()
    {
        return 2 * Lado;
    }
}