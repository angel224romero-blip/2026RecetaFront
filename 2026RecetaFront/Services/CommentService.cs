using System.Net.Http.Json;
using _2026RecetaFront.DTOs.Comments;

namespace _2026RecetaFront.Services
{
    public class CommentService
    {
        private readonly HttpClient _http;

        public CommentService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CommentDtos>> GetCommentsByRecipeId(int recipeId) =>
            await _http.GetFromJsonAsync<List<CommentDtos>>($"api/Recipes/{recipeId}/Comments") ?? new();

        public async Task<bool> AddComment(CommentCreateDto dto)
        {
            var res = await _http.PostAsJsonAsync($"api/Recipes/{dto.RecipeId}/Comments", dto);
            return res.IsSuccessStatusCode;
        }
    }
}
