using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C__01
{
    public class BoxedNumber : IComparable<BoxedNumber>
    {
        private readonly double _number;

        public BoxedNumber(double number)
        {
            _number = number;
        }


        public static BoxedNumber operator +(BoxedNumber a, BoxedNumber b)
            => new BoxedNumber(a._number + b._number);
        public static BoxedNumber operator -(BoxedNumber a, BoxedNumber b)
            => new BoxedNumber(a._number - b._number);
        public int CompareTo(BoxedNumber other) => _number.CompareTo(other._number);


    }
}
