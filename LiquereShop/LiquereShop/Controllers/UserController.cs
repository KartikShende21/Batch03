using LiquereShop.Data;
using LiquereShop.Models.Domain;
using LiquereShop.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LiquereShop.Controllers
{
    public class UserController : Controller
    {
        LiquorShopDb liquordb;
        public UserController(LiquorShopDb liquordb)
        {
            this.liquordb = liquordb;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }


        //Sign In data transfer to db

        [HttpPost]
        [ActionName("SignIn")]
        public IActionResult SignIn(UserModel userModel)
        {
            
                User user1 = new User
                {
                    FirstName = userModel.FirstName,
                    LastName = userModel.LastName,
                    Email = userModel.Email,
                    Password = userModel.Password,
                    PhoneNumber = userModel.PhoneNumber

                };
                liquordb.Add(user1);
          

            liquordb.SaveChanges();

            //return RedirectToAction("Products", "Product");
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }


        [HttpPost]
        public IActionResult LogIn(LogInModel logInmodel)
        {
           

                var user = liquordb.Users.FirstOrDefault(x => x.Email == logInmodel.Email);
                if (user != null && user.Password == logInmodel.Password)
                {
                    //return RedirectToAction("Index", "Home");
                    return RedirectToAction("ProductCart","Product");
                    
                }
               
            
            return View();
        }
        
    }
}
