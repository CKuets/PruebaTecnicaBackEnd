namespace PruebaTecnica.Api.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string> Details { get; set; } = new();

        public static ApiResponse<T> Ok(T data, string message = "Operación exitosa") =>
            new() { Success = true, Message = message, Data = data };

        public static ApiResponse<T> Fail(string message, List<string>? details = null) =>
            new() { Success = false, Message = message, Details = details ?? new() };
    }
}
