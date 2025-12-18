using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generics.oop
{
    public class GenericProcessor<T>
    {
        public T Process(T a, T b, Operation<T> operation)
        {
            return operation(a, b);
        }
    }
}