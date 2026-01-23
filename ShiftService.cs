using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace ShiftUI
{
    internal class ShiftService
    {
        private readonly HttpClient _httpClient;
        private readonly String _baseUrl;

        public ShiftService(HttpClient httpClient, string baseUrl)
        {
            _httpClient = httpClient;
            _baseUrl = baseUrl;
        }

        public async Task<List<Shift>> GetAllShifts()
        {
            var shiftsList = await _httpClient.GetFromJsonAsync<List<Shift>>($"{_baseUrl}/api/Shifts");
            return shiftsList ?? new();
        }

        public async Task<Shift?> GetShiftsByID(int id)
        { 
            return await _httpClient.GetFromJsonAsync<Shift>($"{_baseUrl}/api/Shifts/{id}");
        }

        public async Task<bool> CreateShift(ShiftPost post)
        {
            var response = await _httpClient.PostAsJsonAsync<ShiftPost>($"{_baseUrl}/api/Shifts", post);
            return response.IsSuccessStatusCode;
        }
    }
}
