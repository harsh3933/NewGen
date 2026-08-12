using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCAppProject.Data;
using MVCAppProject.Dto;
using MVCAppProject.Models;

namespace MVCAppProject.Controllers
{
    public class AuthController(AppDbContext context) : Controller
    {
        //private readonly AppDbContext db;
        //public AuthController(AppDbContext context)
        //{

        //    db = context;
            
        //}
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["success"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        public async Task <IActionResult> CreateUser(UserDto dto)
        {
            if(dto== null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                TempData["Fill"] = "Kindly Fill All The Details";
                return RedirectToAction("Register");

            }

            var Existing = await context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if(Existing == null)
            {
                var user = new User
                {
                    Email = dto.Email,
                    Password = dto.Password,
                    Username = dto.Username
                };
               
               


                context.Users.Add(user);
                await context.SaveChangesAsync();
               
            }
            else
            {
                TempData["error"] = "Email already exists";
                return RedirectToAction("Register");
            }
            TempData["success"] = "Registration Successful !!";
            return RedirectToAction("Login");
        }

        public async Task<ActionResult> LoginUser(UserDto dto1)
        {

            if(dto1 == null || string.IsNullOrEmpty(dto1.Email) || string.IsNullOrEmpty(dto1.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill All The Details";
                return View("Login");
            }
            var UserExist = await context.Users.FirstOrDefaultAsync(x => x.Email == dto1.Email);
            
            if (UserExist == null)
            {
                ViewBag.ErrorMessage = "User With This Email Does Not Exits";

                return View("Login");
            }
            else
            {
                if(UserExist.Password == dto1.Password)
                {
                    return RedirectToAction("Index", "DashBoard");
                }

                else
                {
                    ViewBag.ErrorMessage = "Incorrect Password";
                    return View("Login");
                }
            }
        }
    }
}
