using System;
using WpfApp8;

namespace WpfApp1
{
    public class Arccos : Function
    {
        public Arccos(double x) : base(x) { }

        public override double Value()
        {
            return Math.Acos(X);
        }

        public override Function Derivative()
        {
            return new ArccosDer(X);
        }

        public override string Name()
        {
            return "arccos";
        }
    }
}