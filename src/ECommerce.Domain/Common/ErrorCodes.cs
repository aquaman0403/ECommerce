namespace ECommerce.Domain.Common;

public static class ErrorCodes
{
    public const string Success = "10000"; 
    
    public const string Failure = "10001"; 
    public const string Retry = "10002";     
    public const string InternalError = "10009"; 
    
    public const string InvalidAccessToken = "10003";
    public const string InvalidRefreshToken = "10004";
    public const string Forbidden = "10005";       
    public const string Unauthorized = "10006"; 
    
    public const string NotFound = "10007";         
    public const string ValidationError = "10008"; 
    public const string BadRequest = "10010";
    public const string Conflict = "10011";
}