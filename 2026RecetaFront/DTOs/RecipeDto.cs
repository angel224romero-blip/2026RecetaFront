namespace _2026RecetaFront.DTOs
{
    using global::_2026RecetaFront.DTOs.RecipeIngredients;
    using System.ComponentModel.DataAnnotations;

        // DTO de Lectura para mostrar recetas en el frontend
        public class RecipeDtos
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
            public string? Description { get; set; }
            public int Servings { get; set; }
            public int PrepTimeMinutes { get; set; }
            public string Instructions { get; set; } = default!;
            public DateTime CreatedAtUtc { get; set; }

            public string UserId { get; set; } = default!;
            public string? UserName { get; set; }

            public int CategoryId { get; set; }
            public string? CategoryName { get; set; }

            public List<RecipeIngredientDtos> RecipeIngredients { get; set; } = new();
        }

        // DTO para enviar al crear una receta nueva
        public class RecipesCreateDtos
        {
            [Required(ErrorMessage = "El nombre es obligatorio")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
            public string Name { get; set; } = default!;

            [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres")]
            public string? Description { get; set; }

            [Range(1, 100, ErrorMessage = "Las porciones deben ser al menos 1")]
            public int Servings { get; set; } = 1;

            [Range(1, 1440, ErrorMessage = "El tiempo debe ser mayor a 0 minutos")]
            public int PrepTimeMinutes { get; set; } = 15;

            [Required(ErrorMessage = "Las instrucciones son obligatorias")]
            public string Instructions { get; set; } = default!;

            public string UserId { get; set; } = default!;

            [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una categoría válida")]
            public int CategoryId { get; set; }

            public List<RecipeIngredientCreateDtos> RecipeIngredients { get; set; } = new();
        }

    // DTO para editar una receta existente
    public class RecipesUpdateDtos
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = default!;

        [StringLength(250)]
        public string? Description { get; set; }

        [Range(1, 100)]
        public int Servings { get; set; }

        [Range(1, 1440)]
        public int PrepTimeMinutes { get; set; }

        [Required(ErrorMessage = "Las instrucciones son obligatorias")]
        public string Instructions { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una categoría válida")]
        public int CategoryId { get; set; }

        public List<RecipeIngredientUpdateDtos> RecipeIngredients { get; set; } = new();
    }
}
