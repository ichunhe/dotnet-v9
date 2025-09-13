namespace GisApi.Models.Base
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Msg { get; set; }
        public int Code { get; set; }

        // 성공 응답 생성
        public static ApiResponse<T> SuccessResponse(T data, string msg = "Success") =>
            new ApiResponse<T> { Success = true, Data = data, Msg = msg, Code = 200 };

        // 실패 응답 생성
        public static ApiResponse<T> ErrorResponse(string msg, int code = 400) =>
            new ApiResponse<T> { Success = false, Data = default, Msg = msg, Code = code };
    }
}