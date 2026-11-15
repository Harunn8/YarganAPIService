using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;

namespace Helpers.ModelHelper
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public object Result { get; set; }
        public string Message { get; set; }

        public ApiResponse(HttpStatusCode statusCode, object result = null, string message = null)
        {
            StatusCode = (int)statusCode;
            Message = message;
            Result = result;
        }
    }
}