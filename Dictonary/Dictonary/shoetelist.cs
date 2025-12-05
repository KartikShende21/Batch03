using System;
using System.Collections.Generic;

namespace Dictonary
{
    internal class shoetelist<T1, T2>
    {
        public static implicit operator SortedList<object, object>(shoetelist<int, string> v)
        {
            throw new NotImplementedException();
        }
    }
}