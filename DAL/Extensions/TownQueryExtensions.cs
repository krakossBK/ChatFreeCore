using Mapster;
using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class TownQueryExtensions
{
    /// <summary>
    /// получение данных всех городов
    /// </summary>
    /// <returns>List<Town></returns>
    public static List<Town> GetTowns(this IAppDbContext context) => [.. context.Query<Town>()];

    public static Town? GetTown(this IAppDbContext context, int id) => context.Query<Town>()
                                                                              .FirstOrDefault(t => t.Id == id);

    /// <summary>
    /// Для извлечения IdTown (ИД Города из таблицы TOWN) <br />
    /// в таблицу Users при создании нового Пользователя <br /> 
    /// или в иных случаях при изменении данных в поле Фактический Адрес в таблицу Users
    /// <param name="context">this IAppDbContext</param>
    /// <param name="regionFiasId">FiasId субьекта РФ из запроса к DaData => поле regionFiasId</param>
    /// <param name="cityFiasId">FiasId города субьекта РФ  из запроса к DaData => поле CityFiasId</param>
    /// <returns>Id города из таблицы Town</returns>
    public static Town? GetTownRegionCity(this IAppDbContext context, string regionFiasId, string cityFiasId) => context.Query<Town>()
                                                                                                                        .Where(t => t.RegionFiasId == regionFiasId && t.CityFiasId.Equals(Guid.Parse(cityFiasId)))
                                                                                                                        .FirstOrDefault();

    /// <summary>
    /// Для извлечения IdTown (ИД Города из таблицы TOWN) <br />
    /// в таблицу Users при создании нового Пользователя <br /> 
    /// или в иных случаях при изменении данных в поле Фактический Адрес в таблицу Users
    /// <param name="context">this IAppDbContext</param>
    /// <param name="regionFiasId">FiasId субьекта РФ из запроса к DaData => поле regionFiasId</param>
    /// <param name="areaFiasId">FiasId субьекта РФ из запроса к DaData => поле areaFiasId</param>
    /// <returns>Id города из таблицы Town</returns>
    public static Town? GetTownUseRegionArea(this IAppDbContext context, string regionFiasId, string areaFiasId)=> context.Query<Town>()
                                                                                                                           .Where(t => t.RegionFiasId == regionFiasId && t.AreaFiasId == areaFiasId)
                                                                                                                           .FirstOrDefault();
    
    public static Town AddTown(this IAppDbContext context, Town town) => context.Store(town);

    /// <summary>
    /// Получение данных о Городах выбранных для поиска
    /// </summary>
    /// <param name="selectedIds">список ID Городов для поиска</param>
    /// <returns>список Городов</returns>
    public static List<Town> TownTermsSearch(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Town>()
                                                                                                          .Where(w => selectedIds.Contains(w.Id))];

    /// <summary>
    /// Получение данных о Городах выбранных для поиска Контрагента
    /// </summary>
    /// <param name="selectedIds">список Name Городов для поиска</param>
    /// <returns>список Городов</returns>
    public static List<int> TownIdsSearch(this IAppDbContext context, string[] wordSearch) => [.. context.Query<Town>()
                                                                                                         .Where(w => wordSearch.Contains(w.Name))
                                                                                                         .Select(s => s.Id)];

    /// <summary>
    /// получение данных IdS всех городов одного региона
    /// </summary>
    /// <param name="regionName"></param>
    /// <returns>List<Town></returns>
    /// <exception cref="Exception"></exception>
    public static List<Town> GetAllTownsRegionName(this IAppDbContext context, string regionName) => [.. context.Query<Town>().Where(w => w.RegionName == regionName)];

    /// <summary>
    /// Получение данных о наименованиях Городов указанных в подписке 
    /// </summary>
    /// <param name="selectedIds">список ID Городов для поиска</param>
    /// <returns>список наименованйи Городов</returns>
    public static List<string> TownSubScriptionUser(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Town>()
                                                                                                                 .Where(w => selectedIds.Contains(w.Id))
                                                                                                                 .OrderBy(s=>s.Name)
                                                                                                                 .Select(s => s.Name)];
    /// <summary>
    /// Получение данных о Городах указанных в подписке 
    /// </summary>
    /// <param name="selectedIds">список ID Городов для поиска</param>
    /// <returns>список Городов</returns>
    public static List<Town> TownsSubScriptionUser(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Town>()
                                                                                                                 .Where(w => selectedIds.Contains(w.Id))
                                                                                                                 .OrderBy(s=>s.Name)];
    /// <summary>
    /// Получение данных о Городах указанных в подписке TownViewModel
    /// </summary>
    /// <param name="selectedIds">список ID Городов для поиска</param>
    /// <returns>List<TownViewModel> список Городов</returns>
    public static List<TownViewModel> GetTowns(this IAppDbContext context, int[] selectedIds) => [.. context.Query<Town>()
                                                                                                            .Where(w => selectedIds.Contains(w.Id))
                                                                                                            .OrderBy(s=>s.Name)
                                                                                                            .ProjectToType<TownViewModel>()];
}