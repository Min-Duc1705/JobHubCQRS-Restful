using System.Net;

namespace JobHubCQRS.Common.Response
{
    public class ApiErrorResult<T> : ApiResponse<T>
    {
        public List<string>? Errors { get; set; }

        // Lỗi mặc định không rõ nguyên nhân => 500 Internal Server Error
        public ApiErrorResult()
            : this("Something wrong happened. Please try again later")
        {
        }

        // Lỗi có message cụ thể => 400 Bad Request
        public ApiErrorResult(string message)
            : base(false, (int)HttpStatusCode.BadRequest, message)
        {
        }

        // Lỗi có danh sách lỗi (thường từ Validation) => 400 Bad Request
        public ApiErrorResult(List<string> errors)
            : base(false, (int)HttpStatusCode.BadRequest, "Validation failed")
        {
            Errors = errors;
        }

        // Lỗi với status code tùy chỉnh (ví dụ 404, 403...)
        public ApiErrorResult(string message, HttpStatusCode statusCode)
            : base(false, (int)statusCode, message)
        {
        }
    }
}