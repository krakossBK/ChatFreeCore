using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class SmsIntRuClientQueryExtension
{
    /// <summary>
    /// Создать запись в таблице dbo.SmsIntRuClients только для новых пользователей
    /// </summary>
    /// <param name="smsIntRuClient">SmsIntRuClient (SmsText, PhoneNumber)</param>
    /// <returns>Id созданной записи</returns>
    /// <exception cref="Exception"></exception>
    public static int AddSmsIntRuClient(this IAppDbContext context, SmsIntRuClient smsIntRuClient) => context.Store(smsIntRuClient).Id;

    public static SmsIntRuClient GetSmsIntRuClient(this IAppDbContext context, int id) => context.Query<SmsIntRuClient>()
        .FirstOrDefault(e => e.Id == id);

    public static SmsIntRuClient GetLastSmsCode(this IAppDbContext context, int user) => context.Query<SmsIntRuClient>()
        .Where(e => e.IdUser == user)
        .OrderByDescending(d => d.DateSending).Take(1)
        .FirstOrDefault();        

    public static bool DeleteSmsIntRuClient(this IAppDbContext context, int id) => context.Query<SmsIntRuClient>()
        .Where(w => w.Id == id).ExecuteDelete() > 0;

    /// <summary>
    /// Количество попыток отправить код по СМС не более 5 раз в сутки
    /// </summary>
    /// <param name="phoneNumber">Телефон Пользователя</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool CountSmsIntRuClient(this IAppDbContext context, string phoneNumber) => context.Query<SmsIntRuClient>()
        .Count(w => w.PhoneNumber == phoneNumber && w.DateSending.Date == DateTime.UtcNow.Date) < 6;

    /// <summary>
    /// Количество попыток отправить код по СМС за сутки
    /// </summary>
    /// <param name="phoneNumber">номер телефона Пользователя</param>
    /// <returns>Количество попыток - числом </returns>
    /// <exception cref="Exception"></exception>
    public static int SendCountSmsIntRuClient(this IAppDbContext context, string phoneNumber) => context.Query<SmsIntRuClient>()
        .Count(w => w.PhoneNumber == phoneNumber && w.DateSending.Date == DateTime.UtcNow.Date);
}