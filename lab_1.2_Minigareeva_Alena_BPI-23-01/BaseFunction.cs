using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_1._2_Minigareeva_Alena_BPI_23_01
{
    public abstract class BaseFunction
    {
        public double Value { get; protected set; }
        public BaseFunction()
        {
            Value = 0;
        }
        public abstract double GetValue(double x);

        public virtual IDerivative CreateDerivative()
        {
            return null;
        }

    }
}
