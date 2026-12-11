using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TaskManagerMobile.Models;

namespace TaskManagerMobile.Services
{
    internal class ApiService
    {
        private static readonly HttpClient _httpClient = new();
        private const string BaseUrl = "https://localhost:7243/api/"; // Voorlopige URL
        private readonly JsonSerializerOptions _jsonOptions =
                                     new() { PropertyNameCaseInsensitive = true };


        public async Task<List<Categorie>> GetCategorieenAsync()
        {
            var response = await _httpClient.GetAsync(BaseUrl+"Categorieen");

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<Categorie>>(
                json,
                _jsonOptions) ?? new List<Categorie>();
        }


        public async Task<List<Taak>> GetTakenAsync(bool includeFinished = false)
        {
            var response = await _httpClient.GetAsync(BaseUrl + "Taken" + (includeFinished ? "?isFinished=true" : ""));

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<Taak>>(
                json,
                _jsonOptions) ?? new List<Taak>();
        }

        public async Task<Taak> PostTaakAsync(Taak taak)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl + "Taken", taak);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Taak>(
                json,
                _jsonOptions) ?? new Taak();
        }

        public async Task<Taak> PutTaakAsync(Taak taak)
        {
            var response = await _httpClient.PutAsJsonAsync(BaseUrl + "Taken" + $"/{taak.Id}", taak);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Taak>(
                json,
                _jsonOptions) ?? new Taak();
        }

        public async Task DeleteTaakAsync(int taakId)
        {
            var response = await _httpClient.DeleteAsync(BaseUrl + "Taken" + $"/{taakId}");
            response.EnsureSuccessStatusCode();
        }
    }
}

