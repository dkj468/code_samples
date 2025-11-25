namespace PlatformService.Core
{
    public class AppException
    {
        public int ErrorCode { get; set; }
        public string Message { get; set; }
        public string  Error { get; set; } = string.Empty;

        public AppException(int errorCode, string message, string error)
        {
            ErrorCode = errorCode;
            Message = message;
            Error = error;
        }
    }
}
