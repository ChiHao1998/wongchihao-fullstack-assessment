using System.Net;
using System.Text.Json;
using Api.Utility.Attribute;

namespace Api.Model.Contract
{
    public record ResponseWrapper
    {
        [GenericRequired]
        public bool Status { get; set; }
        public dynamic? ResponseData { get; set; }

        [GenericRequired]
        public StatusData StatusData { get; set; } = new StatusData() { StatusCode = 0, Message = "Status code is not defined" };
    }
    public record ResponseWrapper<T>
    {
        [GenericRequired]
        public bool Status { get; set; }
        public T? ResponseData { get; set; }

        [GenericRequired]
        public StatusData StatusData { get; set; } = new StatusData() { StatusCode = 0, Message = "Status code is not defined" };
    }

    public record StatusData
    {
        [GenericRequired]
        public int StatusCode { get; set; }
        [GenericRequired]
        public string Message { get; set; } = string.Empty;
    }

    public record HttpResponseWriter
    {
        public static async ValueTask WriteResponseWrapperToHttpResponseAsync(HttpResponse response, ResponseWrapper responseWrapper, HttpStatusCode statusCode)
        {
            response.ContentType = "application/json";
            response.StatusCode = (int)statusCode;
            using MemoryStream responseStream = new();
            Stream originalResponseBody = response.Body;
            response.Body = originalResponseBody;
            await response.WriteAsync(JsonSerializer.Serialize(responseWrapper));
            return;
        }
    }
}
