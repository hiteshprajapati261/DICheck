namespace PractilePreparation.Domain.Models
{
    public class ResponseModel
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = null!;
        public dynamic Data { get; set; } = null!;  
    }
}
