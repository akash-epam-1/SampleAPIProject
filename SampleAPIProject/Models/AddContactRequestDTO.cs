namespace SampleAPIProject.Models
{
    public class AddContactRequestDTO
    {
        public required string Name { get; set; }
        public string? EmailAddress { get; set; }
        public required string Phone { get; set; }
        public bool Favorite { get; set; }
    }
}
