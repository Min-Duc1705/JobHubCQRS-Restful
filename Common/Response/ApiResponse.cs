using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobHubCQRS.Common.Response
{
    public class ApiResponse<T>
    {
        public bool IsSucceeded { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public ApiResponse() { }

        public ApiResponse(bool isSucceeded, int statusCode, string message)
        {
            IsSucceeded = isSucceeded;
            StatusCode = statusCode;
            Message = message;
        }

        public ApiResponse(bool isSucceeded, int statusCode, string message, T data)
        {
            IsSucceeded = isSucceeded;
            StatusCode = statusCode;
            Message = message;
            Data = data;
        }
    }
}