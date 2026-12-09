
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using TaskManagerWeb.Data;
using TaskManagerWeb.Models;
using System.ComponentModel;

namespace TaskManagerWeb.API_Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly TaskManagerDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountsController(TaskManagerDbContext context, SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _signInManager = signInManager;
        }

        [HttpPost]
        [Route("/api/Login")]  // afwijkende route gedefinieerd voor deze methode.
        public async Task<IdentityUser> LogIn([FromBody] LoginModel model)
        {
            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return _context.Users.First(u => u.UserName ==  User.Identity.Name);
            }
            else
                return _context.Users.FirstOrDefault(u => u.Id == "Dummy");
        }


        // Post: api/IsAuthorized
        [HttpGet]
        [Route("/api/isauthorized")]
        public async Task<IdentityUser> IsAuthorized()
        {
            if (User?.Identity?.IsAuthenticated ?? false)
            {
                // Als aangemeld, zend de user-Id terug
                return _context.Users.First(u => u.UserName == User.Identity.Name);
            }
            else
            {
                return _context.Users.First(u => u.Id == "Dummy");
            }
        }


    }

    public class LoginModel
    {
        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
