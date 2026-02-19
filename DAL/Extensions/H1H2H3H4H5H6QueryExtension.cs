using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class H1H2H3H4H5H6QueryExtension
{
// Получение данных по возрастанию Description

    public static List<H1H2H3H4H5H6> GetH1H2H3H4H5H6(this IAppDbContext context) => [..context.Query<H1H2H3H4H5H6>()
        .OrderBy(o => o.Description)];

    // Получение данных ID 
    public static H1H2H3H4H5H6? GetH1H2H3H4H5H6ID(this IAppDbContext context, int id) => context.Query<H1H2H3H4H5H6>()
        .FirstOrDefault(f => f.Id == id);

    // Получение данных Description 
    public static H1H2H3H4H5H6 GetH1H2H3H4H5H6Description(this IAppDbContext context, string _description) => context.Query<H1H2H3H4H5H6>()
        .FirstOrDefault(f => f.Description == _description);

    // Добавление новой записи
    public static bool AddH1H2H3H4H5H6(this IAppDbContext context, H1H2H3H4H5H6 _H1H2H3H4H5H6) => context.Store(_H1H2H3H4H5H6).Id > 0;

    // Изменение записи

    public static bool UpdateH1H2H3H4H5H6(this IAppDbContext context, H1H2H3H4H5H6 _H1H2H3H4H5H6) => context.UpdateVm(_H1H2H3H4H5H6);

    // Удаление записи

    public static bool DeleteH1H2H3H4H5H6(this IAppDbContext context, int id) => context.Query<H1H2H3H4H5H6>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}