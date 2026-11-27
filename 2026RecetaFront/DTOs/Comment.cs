using System.ComponentModel.DataAnnotations;

namespace _2026RecetaFront.DTOs.Comments
{
    public class CommentDtos
    {
        public int Id { get; set; }
        public string Text { get; set; } = default!;
        public DateTime CreatedAtUtc { get; set; }
        public string UserName { get; set; } = default!;
    }

    public class CommentCreateDto
    {
        [Required(ErrorMessage = "El comentario no puede estar vacío")]
        public string Text { get; set; } = default!;
        public int RecipeId { get; set; }
    }
}
