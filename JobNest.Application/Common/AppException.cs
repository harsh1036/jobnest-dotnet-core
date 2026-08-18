using System.Net;

namespace JobNest.Application.Common;

public sealed class AppException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
