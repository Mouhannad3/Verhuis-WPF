using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerhuisBLDL.BLExceptions
{
    public class DomeinException : Exception
    {
        public DomeinException()
        {
        }

        public DomeinException(string message) : base(message)
        {
        }

        public DomeinException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
