using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace Weather_App_Backend.Models
{
    [Table("users")]
    public class UserModel : BaseModel
    {
        [PrimaryKey("id", false)]
        public string Id { get; set; } // ✅ Use string to match Supabase auth.uid()

        [Column("email")]
        public string Email { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("avatar_url")]
        public string? AvatarUrl { get; set; }
    }
}
