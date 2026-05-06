namespace StudentAdminPortal.API.DTOs
{
    public class StudentUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public int GenderId { get; set; }

        public AddressDto Address { get; set; } = new AddressDto();
    }
}