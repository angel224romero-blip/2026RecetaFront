using System.ComponentModel.DataAnnotations;

namespace _2026RecetaFront.DTOs.RecipeIngredients
    {
        public class RecipeIngredientDtos
        {
            public int Id { get; set; }
            public int IngredientId { get; set; }
            public string IngredientName { get; set; } = default!;
            public string? Unit { get; set; }
            public decimal Quantity { get; set; }
        }

        public class RecipeIngredientCreateDtos
        {
            public int IngredientId { get; set; }
            public decimal Quantity { get; set; }
            [Required(ErrorMessage = "La unidad es obligatoria")]
            public string Unit { get; set; } = "gramos";
    }

    public class RecipeIngredientUpdateDtos
    {
        [Required]
        public int IngredientId { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public decimal Quantity { get; set; }
    }
}

