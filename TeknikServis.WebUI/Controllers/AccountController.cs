using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.WebUI.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        if (!ModelState.IsValid) return View(loginDto);

        var client = _httpClientFactory.CreateClient("TeknikServisApi");
        var options = new JsonSerializerOptions {PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var jsonContent = new StringContent(JsonSerializer.Serialize(loginDto), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("api/auth/login", jsonContent);

        if (response.IsSuccessStatusCode)
        {
            var responseString = await response.Content.ReadAsStreamAsync();
            using var doc = JsonDocument.Parse(responseString);
            string token = doc.RootElement.GetProperty("token").GetString() ?? "";

            HttpContext.Session.SetString("JwtToken", token);
            TempData["SuccessMessage"] = "Giriş başarılı! Yönetim paneline yönlendiriliyorsunuz.";
            return RedirectToAction("Index", "Home"); 
        }

        TempData["ErrorMessage"] = "E-posta adresi veya şifre hatalı!";
        return View(loginDto);
    }

     [HttpGet]
    public IActionResult Register() => View();

     [HttpPost]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        if (!ModelState.IsValid) return View(registerDto);


        var client = _httpClientFactory.CreateClient("TeknikServisApi");
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var jsonContent = new StringContent(JsonSerializer.Serialize(registerDto), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("api/auth/register", jsonContent);

        if (response.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu (E-posta kayıtlı olabilir).";
        return View(registerDto);
    }   
}