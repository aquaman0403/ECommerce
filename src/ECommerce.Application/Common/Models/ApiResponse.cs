using ECommerce.Domain.Common;
using System.Text.Json.Serialization;

namespace ECommerce.Application.Common.Models;

public class ApiResponse<T>
{
    public string? Code { get; set; } 
    
    public string Message { get; set; }
    
    public T? Data { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Errors { get; set; } 
    
    protected ApiResponse(string message) 
    {
        Message = message;
    }
    
    protected ApiResponse(T data, string message = "Thành công", string code = ErrorCodes.Success)
    {
        Data = data;
        Message = message;
        Code = code;
    }
    
    protected ApiResponse(string message, string code, object? errors = null)
    {
        Message = message;
        Code = code;
        Errors = errors;
    }
    
    public static ApiResponse<T> Success(T data, string message = "Thành công") 
        => new(data, message);
    
    public static ApiResponse<T> Fail(string message, string code, object? errors = null) 
        => new(message, code, errors);
}

public class ApiResponse : ApiResponse<object> 
{
    protected ApiResponse(string message) : base(message) {}
    protected ApiResponse(string message, string code, object? errors = null) : base(message, code, errors) {}
    
    public static ApiResponse Success(string message = "Thành công") 
        => new(message) { Code = ErrorCodes.Success };
    
    public new static ApiResponse Fail(string message, string code, object? errors = null) 
        => new(message, code, errors);
}