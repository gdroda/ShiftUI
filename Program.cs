using Microsoft.VisualBasic;
using System.Globalization;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace ShiftUI
{
    internal class ShiftUI
    {
        private static readonly HttpClient _httpclient = new();
        private static readonly string baseURL = "https://localhost:7263";

        static async Task Main(string[] args)
        {
            using var httpClient = new HttpClient();
            var service = new ShiftService(httpClient, baseURL);
            var controller = new ShiftController(service);
            await controller.MainMenu();
        }
    }
}