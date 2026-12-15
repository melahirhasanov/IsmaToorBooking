using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Helpers.Exceptions
{
    public class CapacityExceededException : Exception
    {
        public CapacityExceededException(string message) : base(message) { }
    }
}
