using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eShop.Shared.Models.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public int StatusCode { get; set; }
        public static ApiResponse<T> Ok(T data) => new()
        {
            Success = true,
            Data = data,
            StatusCode = 200
        };
        public ApiResponse<T> Error(string message,int statusCode=500) => new() { 
            Success=false,
            Message = message,
            StatusCode=StatusCode
        };

    }
}
