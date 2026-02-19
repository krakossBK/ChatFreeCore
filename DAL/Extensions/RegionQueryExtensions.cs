using Mapster;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class RegionQueryExtensions
{
    /// <summary>
    /// List<Region> GetRegions
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static List<Region> GetRegions(this IAppDbContext context) => [.. context.Query<Region>()];

    /// <summary>
    /// List<Region> GetRegions And Towns
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static List<RegionViewModel> GetRegionsTowns(this IAppDbContext context) => [.. context.Query<Region>()
                                                                                                  .Include(r => r.Towns)
                                                                                                  .OrderBy(r=>r.Name)
                                                                                                  .ProjectToType<RegionViewModel>()];

    /// <summary>
    /// List<Region> GetRegions
    /// </summary>
    /// <param name="context"></param>
    /// <param name="firstLetter">Первая буква в названии региона</param>
    /// <returns></returns>
    public static List<RegionViewModel> GetRegions(this IAppDbContext context, string firstLetter) => [.. context.Query<Region>()
                                                                                                                 .Where(w=>w.Name.StartsWith(firstLetter))
                                                                                                                 .OrderBy(r=>r.Name)
                                                                                                                 .ProjectToType<RegionViewModel>()];

    /// <summary>
    /// Получение данных о Регионах выбранных для поиска
    /// </summary>
    /// <param name="selectedIds">список ID Регионов для поиска</param>
    /// <returns>список Регинов</returns>
    public static List<Region> RegionTermsSearch(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Region>()
                                                                                                              .Where(w => selectedIds
                                                                                                              .Contains(w.Id))];



    /// <summary>
    /// Получение данные о Регионе по ID
    /// </summary>
    /// <param name="context"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public static Region GetRegion(this IAppDbContext context, int id) => context.Query<Region>()
                                                                                 .FirstOrDefault(f => f.Id == id);



    /// <summary>
    /// Получение данные о Регионе по RegionName 
    /// </summary>
    /// <param name="context"></param>
    /// <param name="regionName"></param>
    /// <returns></returns>
    public static Region GetRegionName(this IAppDbContext context, string regionName) => context.Query<Region>()
                                                                                                .FirstOrDefault(f => f.Name == regionName);

    /// <summary>
    /// Получение данные о Регионе по RegionFiasID
    /// </summary>
    /// <param name="context"></param>
    /// <param name="regionFiasId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentException"></exception>
    public static Region GetNameRegionFiasId(this IAppDbContext context, string regionFiasId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (string.IsNullOrEmpty(regionFiasId))
            throw new ArgumentException($"\"{nameof(regionFiasId)}\" не может быть неопределенным или пустым.", nameof(regionFiasId));

        return context.Query<Region>()
                       .Where(r => r.RegionFiasId.Equals(Guid.Parse(regionFiasId)))
                       .SingleOrDefault();
    }

    /// <summary>
    /// Получение данных о названии Регионов указанных в подписке 
    /// </summary>
    /// <param name="selectedIds">список ID Регионов для поиска</param>
    /// <returns>список Регинов</returns>
    public static List<string> RegionSubScriptionUser(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Region>()
                                                                                                                   .Where(w => selectedIds.Contains(w.Id))
                                                                                                                   .OrderBy(s=>s.Name)
                                                                                                                   .Select(s => s.Name)];
    /// <summary>
    /// Получение данных о Регионах указанных в подписке 
    /// </summary>
    /// <param name="selectedIds">список ID Регионов для поиска</param>
    /// <returns>список Регинов</returns>
    public static List<Region> RegionsSubScriptionUser(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Region>()
                                                                                                                   .Where(w => selectedIds.Contains(w.Id))
                                                                                                                   .OrderBy(s=>s.Name)];
    /// <summary>
    /// Отобразить список регионов и городов в них 
    /// </summary>
    /// <param name="context"></param>
    /// <param name=" int[] selectedIds"> Ids регионов</param>
    /// <returns>List<RegionViewModel></returns>
    public static List<RegionViewModel> GetRegions(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Region>()
                                                                                                                 .Where(w => selectedIds.Contains(w.Id))
                                                                                                                 .OrderBy(r=>r.Name)
                                                                                                                 .ProjectToType<RegionViewModel>()];
}