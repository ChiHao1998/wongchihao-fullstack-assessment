using System.Net;

namespace Api.Error
{
    public partial class ServiceException(string message, HttpStatusCode? statusCode = HttpStatusCode.InternalServerError, ServiceException? innerException = null) : HttpRequestException(message: message, inner: innerException, statusCode: statusCode)
    {
        public int GetStatusCodeNumber() => StatusCode == null ? (int)HttpStatusCode.InternalServerError : (int)StatusCode;
    }
}
