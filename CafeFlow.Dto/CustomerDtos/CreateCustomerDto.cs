namespace CafeFlow.Dto.CustomerDtos
{
    public class CreateCustomerDto
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }
    }
}