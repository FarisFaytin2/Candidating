using System.ComponentModel.DataAnnotations;

namespace UsersAPIDownload.Models
{
    public class UserViewModel
    {
        public int ApiId { get; set; }
        public string? Name { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Website { get; set; }

        // Address
        public string? Street { get; set; }
        public string? Suite { get; set; }
        public string? City { get; set; }
        public string? Zipcode { get; set; }
        public double? Lat { get; set; }
        public double? Lng { get; set; }

        // editable before save
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string? Password { get; set; }
        [StringLength(500, ErrorMessage = "Note cannot exceed 500 characters.")]
        public string? Note { get; set; }
        public bool IsActive { get; set; }
    }
}
