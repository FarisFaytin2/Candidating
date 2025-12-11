namespace UsersAPIDownload.Models
{
    public class User
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Website { get; set; }
        public string? Note { get; set; }
        public byte IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Address>? Addresses { get; set; }
    }
}
