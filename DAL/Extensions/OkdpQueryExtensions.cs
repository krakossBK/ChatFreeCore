using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ChatFreeCore.DAL.Extensions;

public static class OkdpQueryExtensions
{
    /// <summary> проверки кода ОКПД на уникальный кода ОКПД </summary>   
    public static Expression<Func<OkdpCategory, bool>> ByGlobalId(long globalId) => p => p.GlobalId == globalId;

    /// <summary>
    /// получить все коды ОКПД <br />
    /// сортировка по возрастанию по полю Idx от A.  до A.01.11.11.110
    /// .Where(o=> o.IdParents == "0") только для первоначальной загрузки данных в таблицу 
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static IOrderedQueryable<OkdpCategory> GetOkdpAll(this IAppDbContext context) => context.Query<OkdpCategory>()
       
        .OrderBy(o => o.Idx);

    public static IQueryable<OkdpCategory> GetOkdp(this IAppDbContext context, Expression<Func<OkdpCategory, bool>> filter) => context.Query<OkdpCategory>()
                                                                                                                                      .Where(filter)
                                                                                                                                      .AsNoTracking();
    /// <summary>
    /// Получить данные по выбранной категории по ID 
    /// </summary>
    /// <param name="context"></param>
    /// <param name="id">ID </param>
    /// <returns>OkdpCategoryViewModel</returns>
    public static OkdpCategoryViewModel GetOkdp(this IAppDbContext context, int id) => context.Query<OkdpCategory>()
                                                                                              .Where(o => o.Id == id)
                                                                                              .SingleOrDefault()
                                                                                              .Adapt<OkdpCategoryViewModel>();
    /// <summary>
    /// Получить данные по выбранной категории по Idx 
    /// </summary>
    /// <param name="context"></param>
    /// <param name="Idx">Idx </param>
    /// <returns>OkdpCategoryViewModel</returns>
    public static OkdpCategoryViewModel GetOkdp(this IAppDbContext context, string Idx) => context.Query<OkdpCategory>()
                                                                                              .Where(o => o.Idx == Idx)
                                                                                              .SingleOrDefault()
                                                                                              .Adapt<OkdpCategoryViewModel>();

    /// <summary>
    /// получить данные обо всех дочерних категориях ОКПД2
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="id">o.ParentId == id</param>
    /// <returns> List<OkdpCategoryViewModel></returns>
    public static List<OkdpCategoryViewModel> GetOkdpChildAll(this IAppDbContext context, int id) => [.. context.Query<OkdpCategory>()
                                                                                                                .Where(o => o.ParentId == id)
                                                                                                                .OrderBy(o => o.Idx)
                                                                                                                .ProjectToType<OkdpCategoryViewModel>()];


    public static int UpdateLevelOkdp(this IAppDbContext context, int id, int level) => context.Query<OkdpCategory>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(calls => calls
            .SetProperty(f => f.Level, level));

    /// <summary>
    /// список кодов ОКДП2 до Необходимого уровня включительно
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <param name="level">level</param>
    /// <returns>List<OkdpCategoryViewModel></returns>
    public static List<OkdpCategoryViewModel> GetOkdpLevel(this IAppDbContext context, int level) => [.. context.Query<OkdpCategory>()
                                                                                                                .Where(o => o.Level <= level)
                                                                                                                .OrderBy(o => o.Idx)
                                                                                                                .ProjectToType<OkdpCategoryViewModel>()];

    /// <summary>
    /// список кодов ОКДП2 до 4-го уровня включительно
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <returns>List<OkdpCategoryViewModel></returns>
    public static List<OkdpCategoryViewModel> GetOkdpLevel(this IAppDbContext context) => [.. context.Query<OkdpCategory>()
                                                                                                     .Where(o => o.Level <= (int)OkdpLevel.Four)
                                                                                                     .OrderBy(o => o.Idx)
                                                                                                     .ProjectToType<OkdpCategoryViewModel>()];

    public static List<int> GetChildIdsParentOkdp(this IAppDbContext context, int id) => [.. context.Query<OkdpCategory>()
                                                                                           .Where(o => o.ParentId == id)
                                                                                           .OrderBy(o => o.Idx)
                                                                                           .Select(o => o.Id)];

    public static List<string> GetChildIdXsParentOkdp(this IAppDbContext context, int id) => [.. context.Query<OkdpCategory>()
                                                                                           .Where(o => o.ParentId == id)
                                                                                           .OrderBy(o => o.Idx)
                                                                                           .Select(o => o.Idx)];


    /// <summary>
    /// получить все коды ОКПД <br />
    /// для выбранного уровня
    /// </summary>
    /// <param name="context">this IAppDbContext</param>
    /// <param name="level">level</param>
    /// <returns></returns>
    public static IOrderedQueryable<OkdpCategory> GetOkdpAllLevel(
        this IAppDbContext context,
        int level) => context.Query<OkdpCategory>()
                             .Where(o => o.Level == level)
                             .OrderBy(o => o.Idx);



    public static OkdpCategory GetOkdpOne(this IAppDbContext context, int id) => context.Query<OkdpCategory>()
        .Where(o => o.Id == id)
        .SingleOrDefault();

    public static OkdpCategoryViewModel GetOkdpParent(this IAppDbContext context, int id) => context.Query<OkdpCategory>()
        .Where(o => o.Id == id)
        .ProjectToType<OkdpCategoryViewModel>()
        .SingleOrDefault();

    public static List<OkdpCategory> GetOkdpSearch(this IAppDbContext context, string rootWord) => [.. context.Query<OkdpCategory>()
                                                                                                                .Where(c => CheckForString(c.Name, rootWord))
                                                                                                                .OrderBy(o => o.Idx)];

    private static bool CheckForString(string okdpNameValue, string likeSearch)
    {
        var words = okdpNameValue.Split(' ');
        foreach (var word in words)
        {
            var _word = SearchOkdpHelper.TransformingWord(word.ToLower().Trim());
            if (_word.Equals(likeSearch))
                return true;
        }
        return false;
    }

    /// <summary>
    /// список кодов ОКДП2 отобранных для фильтрации
    /// </summary>
    /// <param name="context">IAppDbContext context</param>
    /// <returns>List<OkdpCategory></returns>
    public static List<OkdpSmallViewModel> GetOkdps(this IAppDbContext context, string[] iDx) => [.. context.Query<OkdpCategory>()
                                                                                                         .Where(w => iDx.Contains(w.Idx))
                                                                                                         .OrderBy(o => o.Idx)
                                                                                                         .ProjectToType<OkdpSmallViewModel>()];
}
