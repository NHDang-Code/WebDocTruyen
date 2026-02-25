using WebDocTruyen.Areas.Admin.Models;

namespace WebDocTruyen.Service
{
    public interface IUserService
    {
        Task<List<AdminUserViewModel>> GetAllAsync();
        Task<AdminUserViewModel?> GetByIdAsync(Guid id);
        Task CreateAsync(string userName, string email, string password);
        Task UpdateAsync(AdminUserViewModel model);
        Task DeleteAsync(Guid id);
    }
}