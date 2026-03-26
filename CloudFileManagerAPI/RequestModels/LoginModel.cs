namespace CloudFileManagerAPI.RequestModels
{
    public class LoginModel
    {
        public string UserName { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
