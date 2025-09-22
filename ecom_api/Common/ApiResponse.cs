using System.Net;

namespace ecom_api.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public HttpStatusCode? StatusCode { get; set; } // HTTP status code (200, 400, 500, etc.)
        public string? ErrorCode { get; set; } // User-defined error code (e.g., "USR001")
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string? message = null, HttpStatusCode statusCode = HttpStatusCode.OK )
            => new ApiResponse<T> { Success = true, Data = data, Message = message, StatusCode = statusCode };

        public static ApiResponse<T> Fail(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest, string? errorCode = null)
            => new ApiResponse<T> { Success = false, Message = message, StatusCode = statusCode, ErrorCode = errorCode };
    }
}
