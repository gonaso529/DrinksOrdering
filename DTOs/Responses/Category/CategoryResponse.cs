using DrinksOrdering.DTOs.Responses.Product;

namespace DrinksOrdering.DTOs.Responses
{
    public class CategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public List<ProductResponse> Products { get; set; } = new();
        public bool IsVisible { get; set; }
    }
}
