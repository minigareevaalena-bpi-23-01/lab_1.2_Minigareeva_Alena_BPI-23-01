using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1._2_Minigareeva_Alena_BPI_23_01
{
    public class ArcsinFunction : BaseFunction, IDerivative
    {
        public override double GetValue(double x)
        {
            if (x < -1 || x > 1)
            throw new ArgumentOutOfRangeException("x", "Аргумент длжен быть в диапозоне [-1; 1]");
            Value = Math.Asin(x);
            return Value;
        }
        public double GetDerivateValue (double x)
        {
            if (x < -1 || x > 1)
                throw new ArgumentOutOfRangeException("x", "Аргумент должен быть в диапозоне [-1; 1]");
            return 1 / Math.Sqrt(1 - x * x);

        }
        public override IDerivative CreateDerivative()
        {
            return this;
        }

        public double GetDerivativeValue(double x)
        {
            throw new NotImplementedException();
        }
    }
}
