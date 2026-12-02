namespace WebApplication1.Dtos.CustomerDtos
{
    public record CreateCustomerRequest(string Name, string Email);
    public record UpdateCustomerRequest(string Name, string Email);

    public class GetCustomerResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
