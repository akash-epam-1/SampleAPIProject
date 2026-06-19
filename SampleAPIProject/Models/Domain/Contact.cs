namespace SampleAPIProject.Models.Domain
{
    public class Contact
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public string? EmailAddress { get; set; }
        public required string Phone { get; set; }
        public bool Favorite { get; set; }
    }
}
