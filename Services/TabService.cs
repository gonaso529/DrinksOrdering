using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Tabs;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class TabService : ITabService
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenantService _tenant;

    public TabService(AppDbContext db, ICurrentTenantService tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    // Menú y carrito son necesarios para poder pedir.
    private static bool IsRequired(string key) => key is "menu" or "cart";

    public Task<List<TabDto>> GetPublicAsync(int establishmentId) =>
        Query(_db.Set<Tab>().IgnoreQueryFilters()
            .Where(t => t.EstablishmentId == establishmentId && t.IsVisible));

    public async Task<List<TabDto>> GetMineAsync()
    {
        var establishmentId = _tenant.EstablishmentId;
        var mine = _db.Set<Tab>().Where(t => t.EstablishmentId == establishmentId);

        // La primera vez se crean los tabs por defecto.
        if (!await mine.AnyAsync())
        {
            _db.Set<Tab>().AddRange(
                new Tab { EstablishmentId = establishmentId, Key = "menu", Name = "Menú", SortOrder = 0 },
                new Tab { EstablishmentId = establishmentId, Key = "cart", Name = "Tu pedido", SortOrder = 1 },
                new Tab { EstablishmentId = establishmentId, Key = "tracking", Name = "Seguimiento", SortOrder = 2 });
            await _db.SaveChangesAsync();
        }

        return await Query(mine);
    }

    public async Task<TabDto?> CreateAsync(CreateTabDto dto)
    {
        var establishmentId = _tenant.EstablishmentId;
        var key = dto.Key.Trim().ToLower();

        if (await _db.Tabs.AnyAsync(t => t.EstablishmentId == establishmentId && t.Key == key))
            return null;

        var tab = new Tab
        {
            EstablishmentId = establishmentId,
            Key = key,
            Name = dto.Name.Trim(),
            SortOrder = dto.SortOrder,
            IsVisible = dto.IsVisible
        };

        _db.Tabs.Add(tab);
        await _db.SaveChangesAsync();

        return new TabDto(tab.Id, tab.Key, tab.Name, tab.SortOrder, tab.IsVisible);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTabDto dto)
    {
        var tab = await Find(id);
        if (tab is null) return false;

        tab.Name = dto.Name.Trim();
        tab.SortOrder = dto.SortOrder;
        tab.IsVisible = IsRequired(tab.Key) || dto.IsVisible;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tab = await Find(id);
        if (tab is null || IsRequired(tab.Key)) return false;

        _db.Remove(tab);
        await _db.SaveChangesAsync();
        return true;
    }

    private Task<Tab?> Find(int id)
    {
        var establishmentId = _tenant.EstablishmentId;
        return _db.Set<Tab>().FirstOrDefaultAsync(t => t.Id == id && t.EstablishmentId == establishmentId);
    }

    private static Task<List<TabDto>> Query(IQueryable<Tab> tabs) =>
        tabs.OrderBy(t => t.SortOrder)
            .Select(t => new TabDto(t.Id, t.Key, t.Name, t.SortOrder, t.IsVisible))
            .ToListAsync();
}
