using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PosSystem.Wpf.Services
{
    public class ApiException : Exception
    {
        public ApiException(string message, int? statusCode = null) : base(message)
        {
            StatusCode = statusCode;
        }
        public int? StatusCode { get; }
    }
}
