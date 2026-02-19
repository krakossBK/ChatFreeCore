using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AdProductsQueryExtensions
{
    public static AdProduct? GetAdProduct(this IAppDbContext context, int id) => context.Query<AdProduct>()
        .FirstOrDefault(f => f.Id == id);

    public static List<AdProduct> GetProducts(this IAppDbContext context,  int adId) => [.. context
        .Query<AdProduct>()
        .Where(w => w.AdId == adId)];

    public static IQueryable<AdProduct> GetAdProducts(this IAppDbContext context, int? adId = null, List<int>? adIds = null)
    {
        var query = context.Query<AdProduct>()
            .Include(e => e.OkdpCategory)
            .AsQueryable();

        if (adId.HasValue)
            query = query.Where(w => w.AdId == adId);

        if (adIds != null && adIds.Count != 0)
            query = query.Where(w => adIds.Contains(w.AdId));

        return query;
    }

    public static List<T> GetAdProducts<T>(this IAppDbContext context, int? adId = null, List<int>? adIds = null) => [.. context
        .GetAdProducts(adId, adIds)
        .ProjectToType<T>()];

    public static List<AdProduct> GetAdProductsByCategory(this IAppDbContext context, string categoryIdx) => [.. context
        .Query<AdProduct>()
        .Where(w => w.OkdpCategoryIdx == categoryIdx)];

    public static bool AddAdProducts(this IAppDbContext context, List<AdProduct> products)
    {
        if (products.Count == 0)
            return true;

        using var transaction = context.Database.BeginTransaction();
        foreach (var product in products)
            context.Store(product);
        transaction.Commit();

        return true;
    }

    public static bool UpdateAdProduct(this IAppDbContext context, AdProduct product) => context.Query<AdProduct>().Include(p => p.OkdpCategory)
        .Where(w => w.Id == product.Id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ProductDescription, product.ProductDescription)
            .SetProperty(p => p.AdId, product.AdId)
            .SetProperty(p => p.OkdpCategoryIdx, product.OkdpCategoryIdx)
            .SetProperty(p => p.OkdpCategory.Name, product.OkdpCategory.Name)
            .SetProperty(p => p.Weight, product.Weight)
            .SetProperty(p => p.PricePerWeight, product.PricePerWeight)
            .SetProperty(p => p.Currency, product.Currency)
            .SetProperty(p => p.Unit, product.Unit)) > 0;

    public static bool UpdateAdProducts(this IAppDbContext context, List<AdProduct> products)
    {
        if (products.Count == 0)
            return true;

        using var transaction = context.Database.BeginTransaction();
        foreach (var product in products)
            context.UpdateAdProduct(product);
        transaction.Commit();

        return true;
    }

    public static bool UpdateAdProductPricePerWeight(this IAppDbContext context, AdProduct product) => context.Query<AdProduct>()
        .Where(w => w.Id == product.Id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.PricePerWeight, product.PricePerWeight)) > 0;

    public static bool UpdateAdProductsPricePerWeight(this IAppDbContext context, List<AdProduct> products)
    {
        if (products.Count == 0)
            return true;

        using var transaction = context.Database.BeginTransaction();
        foreach (var product in products)
            context.UpdateAdProductPricePerWeight(product);
        transaction.Commit();

        return true;
    }

    public static bool DeleteAdProducts(this IAppDbContext context, List<int> iDs) => context.Query<AdProduct>()
        .Where(w => iDs.Contains(w.Id))
        .ExecuteDelete() > 0;

    public static bool ClearAdProducts(this IAppDbContext context, List<int> ids) => context.Query<AdProduct>()
        .Where(w => ids.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ProductDescription, "admin")) > 0;
}