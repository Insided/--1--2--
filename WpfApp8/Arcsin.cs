using System;
using WpfApp8;

namespace WpfApp1
{
    public class Arcsin : Function
    {
        public Arcsin(double x) : base(x) { }

        public override double Value()
        {
            return Math.Asin(X);
        }

        public override Function Derivative()
        {
            return new ArcsinDer(X);
        }

        public override string Name()
        {
            return "arcsin";
        }
    }
}