using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace WebDocTruyen.Models
{
    public class UserCredential
    {
        [Key]
        public Guid UserId { get; set; }

        public byte[] PasswordHash { get; set; } = null!;
        public byte[] PasswordSalt { get; set; } = null!;

        public int AccessFailedCount { get; set; } = 0;
        public DateTime? LockoutEnd { get; set; }

        public UserModel User { get; set; } = null!;
    }
}