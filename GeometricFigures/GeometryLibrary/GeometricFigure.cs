namespace GeometryLibrary
{
    public abstract class GeometricFigure
    {
        public string Name { get; protected set; }

        protected GeometricFigure(string name)
        {
            Name = name;
        }

        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();

        public override string ToString()
        {
            return $"{Name} => Area: {CalculateArea():0.00000}   Perimeter: {CalculatePerimeter():0.00000}";
        }
    }
}