using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserEmailToHourQueryExtensions
{
    /// <summary>
    /// Добавление нового ЮзераПоЧасам и получение Id добавленной записи
    /// </summary>
    /// <param name="userEmailToHour">UserEmailToHour userEmailToHour</param>
    /// <returns>newUserEmailToHourId</returns>
    public static int AddUserEmailToHour(this IAppDbContext context, UserEmailToHour userEmailToHour) => context.Store(userEmailToHour).Id;

    /// <summary>
    /// Добавление нового ЮзераПоЧасам
    /// </summary>
    /// <param name="userEmailToHour">UserEmailToHour userEmailToHour</param>
    public static void AddUserEmailToHourDay(this IAppDbContext context, UserEmailToHour userEmailToHour) => context.Store(userEmailToHour);

    /// <summary>
    /// получить данные всех емайлов за указанное время (на конкретный час отправки)
    /// </summary>
    /// <param name="dateTimeT">string dateTimeT</param>
    /// <returns>List<UserEmailToHour></returns>
    public static List<UserEmailToHour> GetEmailToHour(this IAppDbContext context, DateTime dateTimeT) => context.Query<UserEmailToHour>()
        .Where(w => w.DateTimeT == dateTimeT)
        .ToList();

    //Подсчитать количесто записей в таблице UserEmailToHours
    public static int GetUserEmailToHoursCount(this IAppDbContext context) => context.Query<UserEmailToHour>().Count();


    /// <summary>
    /// удалить данные всех емайлов за указанное время (на конкретный час отправки)
    /// </summary>
    /// <param name="dateTimeT">string dateTimeT</param>
    public static bool DeleteEmailToHour(this IAppDbContext context, DateTime dateTimeT) => context.Query<UserEmailToHour>()
        .Where(w => w.DateTimeT == dateTimeT)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Получить данные о Последнем Часе отправки писем <br />
    /// DateTime Last начала отправки писем
    /// </summary>
    /// <returns>DateTimeT</returns>
    public static string GetLastHourToSendEmail(this IAppDbContext context) =>
        //context.Query<UserEmailToHour>()
        //const string query = "SELECT DateTimeT
        //FROM UserEmailToHours
        //WHERE(
        //  Id NOT IN (
        //      SELECT TOP ((SELECT COUNT(*) AS CountRecordsEmail FROM UserEmailToHours AS UserEmailToHours_2) - 1) Id
        //      FROM UserEmailToHours AS UserEmailToHours_1)
        // )";
        // .Where(w=>context.Query<UserEmailToHour>().Count())
        // .Select(s=>s.DateTimeT)
        // .FirstOrDefault();
        throw new NotImplementedException("переделать");


    /// <summary>
    /// Необходимо обновить базу данных по этой дате Часе отправки писем
    /// </summary>
    /// <returns></returns>
    public static bool UpdateDaySendEmail(this IAppDbContext context, int indexT, DateTime dateTimeT) => context.Query<UserEmailToHour>()
        .Where(w => w.IndexT == indexT)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.DateTimeT, dateTimeT)) > 0;
}