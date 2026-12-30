namespace DrinksOrdering.DTOs.Requests.Tabs
{
    public record CreateTabDto(string Key, string Name, int SortOrder, bool IsVisible);
}
