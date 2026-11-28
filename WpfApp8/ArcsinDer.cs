using System;

namespace WpfApp1
{
    public class ArcsinDer : Function
    {
        public ArcsinDer(double x) : base(x) { }

        public override double Value()
        {
            return 1.0 / Math.Sqrt(1 - X * X);
        }

        public override Function Derivative()
        {
            return new ArcsinDer(X);
        }

        public override string Name()
        {
            return "arcsin'";
        }
    }
}