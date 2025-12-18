using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generics.oop
{
    public class CalculatorService
    {
        public int Add(int a, int b)
        {
            Operation<int> addOperation = delegate (int x, int y)
            {
                return x + y;
            };

            var processor = new GenericProcessor<int>();
            return processor.Process(a, b, addOperation);
        }

        public double Multiply(double a, double b)
        {
            Operation<double> multiplyOperation = (x, y) => x * y;

            var processor = new GenericProcessor<double>();
            return processor.Process(a, b, multiplyOperation);
        }
    }
}
