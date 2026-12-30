namespace DrinksOrdering.DTOs.Requests.Category
{
    public class CategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsVisible { get; set; }

    }
}
