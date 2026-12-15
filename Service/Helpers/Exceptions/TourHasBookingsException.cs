using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Helpers.Exceptions
{
    public class TourHasBookingsException : Exception
    {
        public TourHasBookingsException(string message) : base(message) { } 
    }
}
