using Microsoft.AspNetCore.Mvc;
using WebDocTruyen.Areas.Admin.Models;
using WebDocTruyen.Service;

namespace WebDocTruyen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserManager : Controller
    {
        private readonly IUserService _userService;

        public UserManager(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] string userName,
            [FromForm] string email,
            [FromForm] string password)
        {
            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return BadRequest("Missing required fields");
            }

            try
            {
                await _userService.CreateAsync(userName, email, password);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();

            return Json(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromForm] AdminUserViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            await _userService.UpdateAsync(model);
            return Ok(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _userService.DeleteAsync(id);
            return Ok(new { success = true });
        }
    }
}