using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class NewsDefaultQueryExtension
{
    // Получение данных о НОВОСТЯХ с сортировкой по убыванию Дата новости
    public static List<NewsDefault> GetNewsDefault(this IAppDbContext context) => context.Query<NewsDefault>()
        .OrderByDescending(e => e.DateCreate)
        .ToList();

    // Получение данных о 7(семи) последних НОВОСТЯХ с сортировкой по убыванию Дата новости

    public static List<NewsDefault> GetNewsDefault7(this IAppDbContext context) => context.Query<NewsDefault>()
        .OrderByDescending(e => e.DateCreate)
        .Take(7)
        .ToList();
    // Получение данных о последней дате в НОВОСТЯХ

    public static NewsDefault? GetNewsDefaultDateLast(this IAppDbContext context) => context.Query<NewsDefault>()
        .OrderByDescending(e => e.DateCreate)
        .FirstOrDefault();

    // Получение данных о выбранной НОВОСТИ
    public static NewsDefault? GetNewsDefaultID(this IAppDbContext context, int id) => context.Query<NewsDefault>()
        .FirstOrDefault(w => w.Id == id);

    // Добавление новой НОВОСТИ
    // добавляем дату создания новой новости 
    // установив значение по умолчанию как текущее значение даты и времени 
    public static bool AddNewsDefault(this IAppDbContext context, NewsDefault newsdefault)
    {
        newsdefault.DateCreate = DateTime.Now;
        return context.Store(newsdefault).Id > 0;
    }

    // Изменение НОВОСТИ
    public static bool UpdateNewsDefault(this IAppDbContext context, NewsDefault newsdefault) => context.UpdateVm(newsdefault);

    // Удаление НОВОСТИ
    public static bool DeleteNewsDefault(this IAppDbContext context, int id) => context.Query<NewsDefault>()
        .Where(e => e.Id == id)
        .ExecuteDelete() > 0;
}