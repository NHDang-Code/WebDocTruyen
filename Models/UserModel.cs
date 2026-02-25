using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebDocTruyen.Models
{
    public class UserModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public bool IsActive { get; set; } = true;
        public bool IsEmailVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        public UserCredential Credential { get; set; } = null!;
        public ICollection<UserRoleModel> UserRoles { get; set; } = new List<UserRoleModel>();
        public UserProfileModel Profile { get; set; } = null!;
    }
}