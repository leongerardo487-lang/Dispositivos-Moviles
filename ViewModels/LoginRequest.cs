namespace LoginMvcMariaDb.ViewModels
{
    public class LoginRequest
    {
        public string UsuarioEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}