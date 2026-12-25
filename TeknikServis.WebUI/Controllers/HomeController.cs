using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.WebUI.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient("TeknikServisApi");
        var token = HttpContext.Session.GetString("JwtToken");
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    public async Task<IActionResult> Index()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
        {
            return View(new List<Ticket>());
        }

        var client = CreateAuthorizedClient();
        var ticketRes = await client.GetAsync("api/tickets");
        var partRes = await client.GetAsync("api/spareparts");

        var tickets = ticketRes.IsSuccessStatusCode
            ? JsonSerializer.Deserialize<List<Ticket>>(await ticketRes.Content.ReadAsStringAsync(), _jsonOpts) ?? new List<Ticket>()
            : new List<Ticket>();

        ViewBag.SpareParts = partRes.IsSuccessStatusCode
            ? JsonSerializer.Deserialize<List<SparePart>>(await partRes.Content.ReadAsStringAsync(), _jsonOpts) ?? new List<SparePart>()
            : new List<SparePart>();

        return View(tickets);
    }

    [HttpPost]
    public async Task<IActionResult> AddPart(SparePartCreateDto dto)
    {
        var client = CreateAuthorizedClient();
        var res = await client.PostAsJsonAsync("api/spareparts", dto);

        TempData[res.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
            res.IsSuccessStatusCode ? "Yedek parça stoğa eklendi!" : "Parça eklenemedi (Kod kayıtlı olabilir).";

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> AddDeviceAndTicket(string brand, string model, string serialNumber, string problemDescription)
    {
        var client = CreateAuthorizedClient();
        var token = HttpContext.Session.GetString("JwtToken")!;
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        int currentUserId = int.Parse(jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

        var devicePayload = new { brand, model, serialNumber, userId = currentUserId };
        var devRes = await client.PostAsJsonAsync("api/devices", devicePayload);

        if (devRes.IsSuccessStatusCode)
        {
            var devJson = await devRes.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(devJson);
            int createdDeviceId = doc.RootElement.GetProperty("id").GetInt32();

            var ticketPayload = new { deviceId = createdDeviceId, problemDescription };
            var tickRes = await client.PostAsJsonAsync("api/tickets", ticketPayload);

            if (tickRes.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Cihaz ve arıza kaydı başarıyla oluşturuldu!";
            }
            else
            {
                var err = await tickRes.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = $"API Hatası ({tickRes.StatusCode}): {err}";
            }
        }
        else
        {
            var err = await devRes.Content.ReadAsStringAsync();
            TempData["ErrorMessage"] = $"Cihaz Hatası ({devRes.StatusCode}): {err}";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> CompleteTicket(int ticketId, decimal serviceFee, int? sparePartId)
    {
        var client = CreateAuthorizedClient();
        var payload = new
        {
            serviceFee,
            sparePartId = sparePartId == 0 ? null : sparePartId
        };

        var res = await client.PutAsJsonAsync($"api/tickets/{ticketId}/complete", payload);

        TempData[res.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
            res.IsSuccessStatusCode ? "Onarım tamamlandı ve stok güncellendi!" : "Yetersiz stok veya işlem hatası!";

        return RedirectToAction("Index");
    }

    [Route("Home/PageNotFound")]
    public IActionResult PageNotFound() => View("NotFound");
}
