using Microsoft.AspNetCore.Mvc;
using NCC.Models;
using System.Net.Http;

namespace NCC.Controllers
{
    public class SurpriseController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string GoogleScriptUrl = "https://script.google.com/macros/s/AKfycbxGGBbP5Q-RX44zAGtZ56xC7AqeafE3piItNKT79vcIy405JcMxlMi60aXws3uCAtLp/exec";

        public SurpriseController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new UserInfo());
        }

        [HttpPost]
        public async Task<IActionResult> Submit(UserInfo model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            try
            {
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("Name", model.Name),
                    new KeyValuePair<string, string>("District", model.District),
                    new KeyValuePair<string, string>("MobileNumber", model.MobileNumber)
                });

                var response = await _httpClient.PostAsync(GoogleScriptUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Success = true;
                    return View("Index", new UserInfo());
                }
            }
            catch
            {
                // Log error
            }

            return View("Index", model);
        }
    }
}