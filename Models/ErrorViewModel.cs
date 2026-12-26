namespace MovieDataBase.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public string Message { get; set; } = "Ocorreu um erro inesperado.";

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
