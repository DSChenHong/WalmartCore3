using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Exceptions
{
    public class DataException:Exception
    {
        public DataException(string message) : base(message) { }
    }
}
