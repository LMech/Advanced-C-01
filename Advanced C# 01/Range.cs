using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C__01
{
    public  class Range<T> where T : IComparable<T>
    {

        public  T Min { get; }
        public  T Max { get; }

         public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }

        public  bool IsInRange(T value) =>
            value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

        public T Length()
        {
            dynamic min = Min, max = Max;
            return max - min;
        }

    }
}
