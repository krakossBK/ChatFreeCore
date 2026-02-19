using ChatFreeCore.Models;

namespace ChatFreeCore.DAL.Extensions;

public static class VozmozhnostiQueryExtensions
{
    // Получение данных о ВОЗМОЖНОСТЯХ с сортировкой по возрастанию Number

    public static List<Vozmozhnosti> GetVozmozhnosti(this IAppDbContext context)=> context.Query<Vozmozhnosti>().OrderBy(o=>o.Number).ToList();
    

    // Получение данных о выбранной ВОЗМОЖНОСТИ ЛИЧНОГО КАБИНЕТА
    public static Vozmozhnosti GetVozmozhnostiID(this IAppDbContext context,int id)=> context.Query<Vozmozhnosti>().FirstOrDefault(o => o.Number == id);
}