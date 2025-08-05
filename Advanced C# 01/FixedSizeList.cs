using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C__01
{
    public class FixedSizeList<T>
    {
        private readonly T[] _items;
        private int _count;

        public int Capacity { get; }
        public int Count => _count;

        public FixedSizeList(int capacity)
        {
            if (capacity < 1) throw new ArgumentException("Capacity must be positive");
            Capacity = capacity;
            _items = new T[capacity];
            _count = 0;
        }

        public void Add(T value)
        {
            if (_count >= Capacity)
                throw new InvalidOperationException("List is full");
            _items[_count++] = value;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Invalid index");
            return _items[index];
        }
    }

}
