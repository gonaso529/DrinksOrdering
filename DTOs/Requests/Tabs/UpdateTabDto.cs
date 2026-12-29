using System.ComponentModel.DataAnnotations;

namespace DrinksOrdering.DTOs.Requests.Tabs
{
    public class UpdateTabDto
    {
        [Required, StringLength(40)]
        public string Name { get; set; } = "";
        [Range(0, 100)]
        public int SortOrder { get; set; }
        public bool IsVisible { get; set; }
    }
}
