using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Exceptions
{
    public class WalmartException : Exception
    {
        public WalmartException() { }
        public WalmartException(string message) : base(message) { }
    }

}
