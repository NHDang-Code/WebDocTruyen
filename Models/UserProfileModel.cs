using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebDocTruyen.Models
{
    public class UserProfileModel
    {
        [Key]
        public Guid UserId { get; set; }

        public string? AvatarUrl { get; set; }
        public string? CoverUrl { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public UserModel User { get; set; } = null!;
    }
}