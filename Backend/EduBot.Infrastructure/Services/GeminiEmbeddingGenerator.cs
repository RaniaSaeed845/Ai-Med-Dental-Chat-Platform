using EduBot.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EduBot.Infrastructure.Services
{
    public class GeminiEmbeddingGenerator : IEmbeddingGenerator
    {
        private readonly HttpClient _httpClient;
        private readonly string apiKey;

       
        public GeminiEmbeddingGenerator(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            apiKey = config["GeminiEmdeddingModel:ApiKey"]?? throw new InvalidOperationException("Gemini API Key not found in configuration");
            
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text)
        {
            
            var modelName = "text-embedding-004";
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:embedContent?key={apiKey}";

            
            var requestBody = new
            {
                content = new
                {
                    parts = new[]
                    {
                    new { text = text }
                    }
                }
            };

            
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode(); 

            
            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);

            
            var embedding = doc.RootElement.GetProperty("embedding").GetProperty("values");
            var vector = embedding.EnumerateArray().Select(e => e.GetSingle()).ToArray();

            return vector;
        }
    }
}
