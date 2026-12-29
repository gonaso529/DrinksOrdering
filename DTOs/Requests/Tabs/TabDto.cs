namespace DrinksOrdering.DTOs.Requests.Tabs
{
    public record TabDto(int Id, string Key, string Name, int SortOrder, bool IsVisible);
}
