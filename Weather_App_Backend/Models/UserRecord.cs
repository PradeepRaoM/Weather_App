using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;

namespace Weather_App_Backend.Models
{
    [Table("users")]
    public class UserRecord : BaseModel
    {
        [PrimaryKey("id", false)]
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [Column("email")]
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [Column("username")]
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [Column("avatar_url")]
        [JsonPropertyName("avatar_url")]
        public string? AvatarUrl { get; set; }
    }
}
