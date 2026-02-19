using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserEmailToHourGeneralDataQueryExtensions
{
    /// <summary>
    /// Добавление час отправки писем для рассылки <br />
    /// час начала отправки писем <br />
    /// startDaySendEmail = DateTime.UtcNow; <br />
    /// C.StartHourSendEmail = startDaySendEmail.Hour; <br />
    /// то есть: <br />
    /// hourToSendEmail = DateTime.UtcNow.Hour;
    /// </summary>
    /// <param name="hourToSendEmail">int HOUR </param>
    /// <returns></returns>
    public static bool SetHourToSendEmail(this IAppDbContext context, int hourToSendEmail) => context
        .Store(new UserEmailToHourGeneralData { StartHourSendEmail = hourToSendEmail }).Id > 0;

    /// <summary>
    /// Время Ч <br />
    /// Час (int) начала отправки писем
    /// </summary>
    /// <returns></returns>
    public static int GetHourToSendEmail(this IAppDbContext context) => context.Query<UserEmailToHourGeneralData>().FirstOrDefault()?.StartHourSendEmail ?? 0;


    /// <summary>
    /// удалить данные из таблицы UserEmailToHourGeneralData <br />
    /// для заданного региона
    /// </summary>
    /// <returns>True OR False</returns>
    public static bool DeleteUserEmailToHourGeneralData(this IAppDbContext context) => context.Query<UserEmailToHourGeneralData>().ExecuteDelete() > 0;

    /// <summary>
    /// удалить данные  конкретный час <br />
    /// для заданного региона
    /// </summary>
    /// <param name="startHourSendEmail">int HOUR</param>
    /// <returns></returns>
    public static bool DeleteEmailToHour(this IAppDbContext context, int startHourSendEmail) => context.Query<UserEmailToHourGeneralData>()
        .Where(w => w.StartHourSendEmail == startHourSendEmail)
        .ExecuteDelete() > 0;
}