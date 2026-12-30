namespace Api.Model.Contract.Response
{
    public class PostLoginResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
