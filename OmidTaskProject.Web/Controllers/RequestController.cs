using Microsoft.AspNetCore.Mvc;
using OmidTaskProject.Application.DTOs;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace OmidTaskProject.Web.Controllers;

public class RequestController : Controller
{
    private readonly IHttpClientFactory _http;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public RequestController(IHttpClientFactory http)
    {
        _http = http;
    }

    private HttpClient CreateClient()
    {
        var client = _http.CreateClient();
        client.BaseAddress = new Uri("https://localhost:7128/"); // API base
        var token = HttpContext.Session.GetString("jwt");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    // List of requests for a merchant
    [HttpGet]
    public async Task<IActionResult> Index(Guid merchantId)
    {
        var client = CreateClient();
        var res = await client.GetAsync($"api/request?merchantId={merchantId}");
        if (!res.IsSuccessStatusCode) return View(new List<RequestDto>());

        var json = await res.Content.ReadAsStringAsync();
        var list = JsonSerializer.Deserialize<List<RequestDto>>(json, _jsonOptions) ?? new List<RequestDto>();
        ViewBag.MerchantId = merchantId;
        return View(list);
    }

    // Request details
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var client = CreateClient();
        var res = await client.GetAsync($"api/request/{id}");
        if (!res.IsSuccessStatusCode) return NotFound();

        var json = await res.Content.ReadAsStringAsync();
        var dto = JsonSerializer.Deserialize<RequestDto>(json, _jsonOptions);
        return View(dto);
    }

    // Create request form
    [HttpGet]
    public async Task<IActionResult> Create(Guid merchantId)
    {
        // optionally fetch request types from API for dropdown
        var client = CreateClient();
        var typesRes = await client.GetAsync("api/requesttype");
        var types = new List<RequestTypeDto>();
        if (typesRes.IsSuccessStatusCode)
        {
            var json = await typesRes.Content.ReadAsStringAsync();
            types = JsonSerializer.Deserialize<List<RequestTypeDto>>(json, _jsonOptions) ?? new();
        }

        ViewBag.RequestTypes = types;
        return View(new CreateRequestDto { MerchantId = merchantId });
    }

    // Handle request creation
    [HttpPost]
    public async Task<IActionResult> Create(CreateRequestDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var client = CreateClient();
        var json = JsonSerializer.Serialize(model);
        var res = await client.PostAsync("api/request",
            new StringContent(json, Encoding.UTF8, "application/json"));

        if (!res.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Failed to create request.");
            return View(model);
        }

        return RedirectToAction("Index", new { merchantId = model.MerchantId });
    }

    // Cancel request
    [HttpPost]
    public async Task<IActionResult> Cancel(Guid id, string reason)
    {
        var client = CreateClient();
        var json = JsonSerializer.Serialize(new { reason });
        var res = await client.PutAsync($"api/request/{id}/cancel",
            new StringContent(json, Encoding.UTF8, "application/json"));

        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = "Failed to cancel request.";
        }

        return RedirectToAction("Details", new { id });
    }
}
