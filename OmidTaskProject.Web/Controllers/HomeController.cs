using Microsoft.AspNetCore.Mvc;
using OmidTaskProject.Application.DTOs;
using System.Text.Json;

namespace OmidTaskProject.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _http;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public HomeController(IHttpClientFactory http)
    {
        _http = http;
    }

    private HttpClient CreateClient()
    {
        var client = _http.CreateClient();
        client.BaseAddress = new Uri("https://localhost:7128");
        var token = HttpContext.Session.GetString("jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<IActionResult> Index()
    {
        // اگر Merchant انتخاب شده، مستقیم داشبورد Merchant رو نشون بده
        var selectedMerchantId = HttpContext.Session.GetString("SelectedMerchantId");
        if (!string.IsNullOrEmpty(selectedMerchantId))
        {
            ViewBag.SelectedMerchantId = selectedMerchantId;
        }

        // لیست Merchantها برای کاربر System
        var client = CreateClient();
        var res = await client.GetAsync("api/merchant");
        var merchants = new List<MerchantDto>();
        if (res.IsSuccessStatusCode)
        {
            var json = await res.Content.ReadAsStringAsync();
            merchants = JsonSerializer.Deserialize<List<MerchantDto>>(json, _jsonOptions) ?? new();
        }

        return View(merchants);
    }

    [HttpPost]
    public IActionResult SelectMerchant(Guid merchantId)
    {
        HttpContext.Session.SetString("SelectedMerchantId", merchantId.ToString());
        return RedirectToAction("Index");
    }

    public IActionResult ClearMerchant()
    {
        HttpContext.Session.Remove("SelectedMerchantId");
        return RedirectToAction("Index");
    }
}
