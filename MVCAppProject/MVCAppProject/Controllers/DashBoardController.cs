using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MVCAppProject.Data;
using MVCAppProject.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MVCAppProject.Controllers
{
    public class DashBoardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var data = context.Products.Select(x => new ProductDto { Id = x.Id, Colour = x.Colour, Description = x.Description, Price = x.Price, ProductName = x.ProductName}).ToList();
            return View(data);
        }

        public IActionResult Productform()
        {
            return View();
        }

        public async Task <IActionResult> CreateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Plese fill all the details";
                return View("Productform");
            }

            context.Products.Add(new Models.Product
            {
                Colour = dto.Colour,
                Description = dto.Description,
                Price = dto.Price,
                ProductName = dto.ProductName

            });

           await context.SaveChangesAsync();

            return RedirectToAction("Index");
            
        }

        public async Task <IActionResult> DeleteProduct( int ProductId)
        {

            var delete = await context.Products.FirstOrDefaultAsync(x=>x.Id == ProductId);
            context.Products.Remove(delete);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult EditProductform(int Id)
        {
           
            var data = context.Products.Select(x=> new ProductDto 
            { Id = x.Id, ProductName = x.ProductName, Colour = x.Colour, Price=x.Price, Description= x.Description}).FirstOrDefault(x=>x.Id == Id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> EditProductform(ProductDto dto)
        {
            if(dto == null)
            {
                ViewBag.ErrorMessage = "Plese fill all the details";
                return View("EditProductform");
            }

            else
            {
                ViewBag.Success = "Product Updated Successfully !!";
            }

            var data = context.Products.FirstOrDefault(x => x.Id == dto.Id);

            data.Price = dto.Price;
            data.Colour = dto.Colour;
            data.Description = dto.Description;
            data.ProductName = dto.ProductName;

            context.Products.Update(data);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
            
        }

        public IActionResult GenerateJwtToken(UserDto dto)
        {
            var jwthandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("caf91fe335be3e27c811a51324cf2dcd7eb36b9de06ca1d99ae1035b06894a03");

            var tokenDestriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name,dto.Email),
                }),
                Expires = DateTime.UtcNow.AddDays(5),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256Signature)
            };
            var token1 = jwthandler.CreateToken(tokenDestriptor);
            return Ok(jwthandler.WriteToken(token1));
        }
    }
}
