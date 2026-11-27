using _2026RecetaFront.DTOs;
using System.Net.Http.Json;

namespace _2026RecetaFront.Services
{
    public class RecipeService
    {
        private readonly HttpClient _http;

        public RecipeService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<RecipeDtos>> GetRecipes() =>
            await _http.GetFromJsonAsync<List<RecipeDtos>>("api/Recipes") ?? new();

        public async Task<RecipeDtos?> GetRecipeById(int id) =>
            await _http.GetFromJsonAsync<RecipeDtos>($"api/Recipes/{id}");

        public async Task<RecipeDtos?> CreateRecipe(RecipesCreateDtos dto)
        {
            var res = await _http.PostAsJsonAsync("api/Recipes", dto);
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<RecipeDtos>();
        }
    }
}
