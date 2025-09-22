using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1._2_Minigareeva_Alena_BPI_23_01
{
    public class ArcosFunction : BaseFunction
    {
        public override double GetValue(double x)
        {
            if (x < -1 || x > 1)
                throw new ArgumentOutOfRangeException("x", "Аргумент должне быть в диапозоне [-1; 1]");
            Value = Math.Acos(x);
            return Value;
        }
        public override IDerivative CreateDerivative()
        {
            return new ArccosDerivative();
        }

    }
    public class ArccosDerivative : IDerivative
    {
        public double GetDerivativeValue (double x)
        {
            if (x < -1 || x > 1)
                throw new ArgumentOutOfRangeException("x", "Аргумент должен быть  в диапозоне [-1; 1]");
            return -1 / Math.Sqrt(1 - x * x);
        }
    }
    
}
