using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generics.oop
{
    public class ReportService
    {
        public List<object> GenerateSquareReport(List<int> numbers)
        {
            Operation<int> squareOperation = delegate (int x, int y)
            {
                return x * y;
            };

            var processor = new GenericProcessor<int>();
            var report = new List<object>();

            foreach (var number in numbers)
            {
                int square = processor.Process(number, number, squareOperation);

                var tempResult = new
                {
                    Number = number,
                    Square = square
                };

                report.Add(tempResult);
            }

            return report;
        }
    }
}
