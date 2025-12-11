namespace UsersAPIDownload.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string? Street { get; set; }
        public string? Suite { get; set; }
        public string? City { get; set; }
        public string? Zipcode { get; set; }
        public double? Lat { get; set; }
        public double? Lng { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
