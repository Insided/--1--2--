using System;

namespace WpfApp1
{
    public abstract class Function
    {
        private double x = 0;

        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public Function(double x)
        {
            X = x;
        }

        public virtual double Value()
        {
            return 0;
        }

        public abstract Function Derivative();

        public virtual string Name()
        {
            return "f";
        }
    }
}