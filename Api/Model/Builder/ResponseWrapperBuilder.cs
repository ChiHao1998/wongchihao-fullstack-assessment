using Api.Model.Contract;

namespace Api.Model.Builder
{
    public interface ISpecifyResult
    {
        ISpecifyData SuccessWithStatus(int statusCode, string statusMessage);
        ISpecifyData FailWithStatus(int statusCode, string statusMessage, Exception? exception);
    }

    public interface ISpecifyData
    {
        ResponseWrapperBuilder WithData<T>(T data);
        ResponseWrapper Build();
    }

    public class ResponseWrapperBuilder : ISpecifyResult, ISpecifyData
    {
        private ResponseWrapper responseWrapper = new();

        public ResponseWrapper Build() => responseWrapper;

        public ISpecifyData SuccessWithStatus(int statusCode, string statusMessage)
        {
            StatusData statusData = new() { StatusCode = statusCode, Message = statusMessage };
            responseWrapper.Status = true;
            responseWrapper.StatusData = statusData;
            return this;
        }

        public ISpecifyData FailWithStatus(int statusCode, string statusMessage, Exception? exception = null)
        {
            StatusData statusData = new() { StatusCode = statusCode, Message = statusMessage };
            responseWrapper.Status = false;
            responseWrapper.StatusData = statusData;
            return this;
        }

        public ResponseWrapperBuilder WithData<T>(T data)
        {
            responseWrapper.ResponseData = data;
            return this;
        }

        public object? GetResponseData()
        {
            return responseWrapper.ResponseData;
        }
    }
}
