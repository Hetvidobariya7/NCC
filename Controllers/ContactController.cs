using Microsoft.AspNetCore.Mvc;
using NCC.Models;
using System.Net.Http;

namespace NCC.Controllers
{
    public class ContactController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string GoogleScriptUrl = "https://script.google.com/macros/s/AKfycbzlt9s_PbvktUNsU5YqM-xqAdfpFttRJTpjF3i-a8VRW5ZBCYq_MLcXgwXPJb2h1kKW4w/exec";

        public ContactController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactFormModel());
        }

        [HttpPost]
        public async Task<IActionResult> Submit(ContactFormModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            try
            {
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("FormType", "Contact Us"),
                    new KeyValuePair<string, string>("Name", model.Name),
                    new KeyValuePair<string, string>("Email", model.Email),
                    new KeyValuePair<string, string>("PhoneNumber", model.PhoneNumber),
                    new KeyValuePair<string, string>("Subject", model.Subject),
                    new KeyValuePair<string, string>("Message", model.Message)
                });

                var response = await _httpClient.PostAsync(GoogleScriptUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Success = true;
                    return View("Index", new ContactFormModel());
                }
            }
            catch (Exception ex)
            {
                // Log error here
            }

            ViewBag.Error = "There was an error sending your message.";
            return View("Index", model);
        }
    }
}