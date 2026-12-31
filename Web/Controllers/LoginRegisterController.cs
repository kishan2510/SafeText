using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SafeText.Constant;
using SafeText.Models;
using System.Text;

namespace SafeText.Controllers
{
    public class LoginRegisterController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginRegisterController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // Return the view with validation errors
            }

            var loginData = new { username = model.Username, password = model.Password };
            var client = _httpClientFactory.CreateClient();
            var apiUrl = $"{BaseURL.BaseUrl}LoginRegister/login"; // Use the BaseURL constant

            var content = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrl, content);

            var errorResponse = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync());
            ViewBag.ErrorMessage = errorResponse.message; 
            if (response.IsSuccessStatusCode)
            {
                // Redirect to the homepage upon successful login
                return RedirectToAction("Index", "Home");
            }

            // Handle error response
           
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Register model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // Return the view with validation errors
            }

            var registerData = new { name = model.Name, username = model.Username, password = model.Password };
            var client = _httpClientFactory.CreateClient();
            var apiUrl=$"{BaseURL.BaseUrl}LoginRegister/register";
            var content = new StringContent(JsonConvert.SerializeObject(registerData), Encoding.UTF8, "application/json");
            var response=await client.PostAsync(apiUrl,content);

            var errorResponse = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync());
            ViewBag.ErrorMessage = errorResponse.message;
            int code = Convert.ToInt32(errorResponse.errorcode);
            if (code==0)
            {
                // Redirect to the homepage upon successful login
                return RedirectToAction("Index", "Home");
            }
           
           
            return View();
        }
    }
}
