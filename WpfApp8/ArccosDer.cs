using System;

namespace WpfApp1
{
    public class ArccosDer : Function
    {
        public ArccosDer(double x) : base(x) { }

        public override double Value()
        {
            return -1.0 / Math.Sqrt(1 - X * X);
        }

        public override Function Derivative()
        {
            return new ArccosDer(X);
        }

        public override string Name()
        {
            return "arccos'";
        }
    }
}