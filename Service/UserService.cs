using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WebDocTruyen.Areas.Admin.Models;
using WebDocTruyen.Data;
using WebDocTruyen.Models;

namespace WebDocTruyen.Service
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdminUserViewModel>> GetAllAsync()
        {
            return await _context.Users
                .Select(u => new AdminUserViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    IsEmailVerified = u.IsEmailVerified,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<AdminUserViewModel?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new AdminUserViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    IsActive = u.IsActive,
                    IsEmailVerified = u.IsEmailVerified,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(string userName, string email, string password)
        {
            CreatePasswordHash(password, out byte[] hash, out byte[] salt);

            var user = new UserModel
            {
                UserName = userName,
                Email = email,
                Credential = new UserCredential
                {
                    PasswordHash = hash,
                    PasswordSalt = salt
                }
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AdminUserViewModel model)
        {
            var user = await _context.Users.FindAsync(model.Id);
            if (user == null) return;

            user.UserName = model.UserName;
            user.Email = model.Email;
            user.IsActive = model.IsActive;
            user.IsEmailVerified = model.IsEmailVerified;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Credential)
                .Include(u => u.Profile)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        private void CreatePasswordHash(string password,
            out byte[] passwordHash,
            out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(password));
        }
    }
}