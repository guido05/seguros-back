namespace Application.Dtos.Generic
{
    public class ApiResponse<T>
    {
       public int Code { get; set; }
       public string Message { get; set; } = string.Empty;
       public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Operación exitosa", int code = 200)
           => new() { Code = code, Message = message, Data = data };

        public static ApiResponse<T> Fail(string message, int code = 400)
            => new() { Code = code, Message = message, Data = default };
    }
}
