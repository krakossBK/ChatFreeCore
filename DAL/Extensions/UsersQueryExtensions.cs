using Mapster;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ChatFreeCore.DAL.Extensions;

public static class UsersQueryExtensions
{  

    public static T? GetUser<T>(this IAppDbContext context, int id) => context.GetUser(id).Adapt<T>();

    public static Task<User> GeUserAsync(this IAppDbContext context, int Id) => context.Query<User>()
        .FirstOrDefaultAsync(o => o.Id == Id);

    /*
    для примера ->> 
     2025  krakoss fixme
    public static T? GetUserToViewModel<T>(this IAppDbContext context, int id) => context.Query<User>()
        .Where(u => u.Id == id)
        .Include(u => u.Town)
        .SingleOrDefault()
        .Adapt<T>();
    */


    /// <summary>
    /// Отобразить данные на Юзера по его userId 
    /// </summary>
    /// <param name="emailAlert">разрешил ли пользователь отправку на Емайл</param>
    public static User? GetUser(this IAppDbContext context, int id, bool? emailAlert = null)
    {
        var query = context.Query<User>();

        query = query.Where(f => f.Id == id);

        if (emailAlert.HasValue)
            query = query.Where(w => w.EmailAlert == emailAlert);

        return query.FirstOrDefault();
    }
    /// <summary>
    /// Отобразить урезанные данные на Юзера по его userId 
    /// </summary>
    public static User? GetUserLight(this IAppDbContext context, int id) => context.Query<User>()
                                                                                   .Where(u => u.Id == id)
                                                                                   .SingleOrDefault();

    public static List<T> GetUsers<T>(
        this IAppDbContext context,
        List<int>? ids = null,
        int? moderateResultId = null,
        bool? isDeleted = null,
        bool? emailAlert = null) => [.. context
        .GetUsers(ids, moderateResultId, isDeleted, emailAlert)
        .ProjectToType<T>()];

    /// <summary>
    /// Создать список Пользователей 
    /// </summary>
    /// <param name="ids"></param>
    /////// <param name="checkedInSbis"></param>
    /// <param name="moderateResultId"></param>
    /////// <param name="townId"></param>
    /// <param name="isDeleted">Включать ли в список Удаленных Пользователей если ДА или НЕТ то включать или не включать <br />
    /// если  пусто то не включать</param>
    /// <returns></returns>
    public static IQueryable<User> GetUsers(
        this IAppDbContext context,
        List<int>? ids = null,
        int? moderateResultId = null,
        //int? townId = null,
        bool? isDeleted = null,
        bool? emailAlert = null)
    {
        var query = context.Query<User>();

        if (isDeleted.HasValue)
            query = query.Where(w => w.Deleted == isDeleted);

        if (ids != null)
        {
            if (ids.Count != 0)
                query = query.Where(w => ids.Contains(w.Id));
            //query += " and Id in (" + string.Join(",", ids) + ")";
            else
                return query;
        }

        if (moderateResultId.HasValue)
            query = query.Where(w => w.ModerateResult == (ModerateResults)moderateResultId);
        //query += $" and ModerateResultId = {moderateResultId.Value}";

        // 2025  krakoss fixme
        ////if (townId.HasValue)
        ////    query = query.Where(w => w.CityId == townId);
        //////query += " and CityId = " + townId.Value;

        if (emailAlert.HasValue)
            query = query.Where(w => w.EmailAlert == emailAlert);
        //query += " and EmailAlert = " + (emailAlert.Value ? 1 : 0);


        return query;
    }

    public static bool UpdateUserCurrentRespondentId(this IAppDbContext context, int userId, int respondentId) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e.SetProperty(p => p.CurrentRespondentId, respondentId)) > 0;

    


   
    ///// <summary>
    ///// Id Respondent...ов с кем у Usera был диалог  (Messages) 
    ///// </summary>
    ///// <param name="userId"></param>
    ///// <returns></returns>
    //public static List<int> GetOpenDialogRespondentIds(this IAppDbContext context, int userId) => [.. context.Query<User>().First(w => w.Id == userId).OpenDialogRespondentIds.Split(',').Select(d => Convert.ToInt32(d))];

    //public static bool UpdateOpenDialogRespondentIds(this IAppDbContext context, int userId, List<int> respondentIds) => context.Query<User>()
    //    .Where(w => w.Id == userId)
    //    .ExecuteUpdate(e => e.SetProperty(p => p.OpenDialogRespondentIds, string.Join(",", respondentIds))) > 0;

    ///// <summary>
    ///// Проставляет данные в поле Rating таблицы Users для нескольких пользователей за 1 раз
    ///// </summary>
    ///// <param name="newUserRatings">ключ - Id пользователя, значение - значение рейтинга</param>
    //public static void UpdateUserRatings(this IAppDbContext context, Dictionary<int, float>? newUserRatings)
    //{
    //    if (newUserRatings == null || !newUserRatings.Keys.Any())
    //        return;
    //    using var transaction = context.Database.BeginTransaction();

    //    foreach (var (userId, rating) in newUserRatings)
    //        context.Query<User>()
    //            .Where(w => w.Id == userId)
    //            .ExecuteUpdate(e => e.SetProperty(p => p.Rating, rating));

    //    transaction.Commit();
    //}

    public static bool UpdateUserModerateResult(this IAppDbContext context, int userId, int moderateResultId) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResult, (ModerateResults)moderateResultId)) > 0;

    public static bool UpdateUserPassword(this IAppDbContext context, int userId, string password) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Password, password)) > 0;

    public static bool UpdateUserLastOnline(this IAppDbContext context, int userId, DateTime lastOnline) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.LastOnline, lastOnline)) > 0;

    public static bool UpdateUserDeleted(this IAppDbContext context, int userId, bool deleted, bool emailConfirmed) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Deleted, deleted)
            .SetProperty(p => p.EmailConfirmed, emailConfirmed)) > 0;

    public static int AddUser(this IAppDbContext context, User user) => context.Store(user).Id;

    public static bool UpdateUser(this IAppDbContext context, User user) => context.UpdateVm(user);

    /// <summary>
    /// найти FirstOrDefault User при условии что он не удален с сайта <br />
    /// то есть .Deleted == false
    /// </summary>
    /// <param name="context">AppDbContext</param>
    /// <param name="email">email</param>
    /// <returns>USER</returns>
    public static User? GetUserByEmail(this IAppDbContext context, string email) => context.Query<User>()
        .FirstOrDefault(f => f.Email == email && f.Deleted == false);

    /// <summary>
    /// проверить уникальность емайл при входе на сайт<br />
    /// у последнего по Id  юзера с этим емайл 
    /// </summary>
    /// <param name="context">appDbContext</param>
    /// <param name="email">email</param>
    /// <returns></returns>
    public static User? GetUserByEmailLogin(this IAppDbContext context, string email) => context.Query<User>()
        .OrderBy(f => f.Id)
        .LastOrDefault(f => f.Email == email);

    public static bool IsUserEmailUnique(this IAppDbContext context, string email, bool removedFromSite) => context.Query<User>()
        .Where(w => w.Deleted == removedFromSite)
        .All(f => f.Email != email);

   

    public static User? GetUserByToken(this IAppDbContext context, string token) => context.Query<User>()
        .FirstOrDefault(f => f.VerificationCode == token);

    /// <summary>
    /// запишем в БД данные о событии успешного подтверждения Email адреса и включим подписку на емайл 
    /// </summary>
    public static bool UpdateUserEmailConfirmed(this IAppDbContext context, int userId, bool emailConfirmed, bool emailAlert) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.EmailConfirmed, emailConfirmed)
            .SetProperty(p => p.EmailAlert, emailAlert)) > 0;

    // 2025 krakoss 
    /////// <summary>
    /////// Обновить данные EmailAlert по  UserId
    /////// </summary>
    ////public static bool UpdateUserEmailConfirmed(this IAppDbContext context, int userId, bool emailAlert) => context.Query<User>()
    ////    .Where(w => w.Id == userId)
    ////    .ExecuteUpdate(e => e
    ////        .SetProperty(p => p.EmailAlert, emailAlert)) > 0;

    public static bool SelectUserEmailConfirmed(this IAppDbContext context, int userId) => context.Query<User>()
        .Any(f => f.Id == userId && f.EmailConfirmed);

    public static bool UpdateUserResetPassword(this IAppDbContext context, int userId, string token, string password) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Password, password)
            .SetProperty(p => p.VerificationCode, token)) > 0;


   

    public static bool UpdateVerificationCode(this IAppDbContext context, int userId, string token) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.VerificationCode, token)) > 0;

    public static bool DeleteVerificationCode(this IAppDbContext context, int userId) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.VerificationCode, (string?)null)
            .SetProperty(p => p.GenerateSessionId, "ca70df39")) > 0;

    /// <summary>
    /// Первоначальная загрузка фото логотипа Юзера => до модерации Админом 
    /// </summary>    
    public static bool UpdateUserLogoUrl(this IAppDbContext context, int userId, string userlogourl, DateTime UserLogoDate) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.UserLogoUrl, userlogourl)
            .SetProperty(p => p.UserLogoDate, UserLogoDate)
            .SetProperty(p => p.ModerateResultLogo, ModerateResults.Declined)) > 0;

    /// <summary>
    /// Все пользователи с новым ЛОГОТИПОМ => для модерации Админом сайта
    /// </summary>
    public static IQueryable<User> GetUsersLogo(this IAppDbContext context, int moderateResultLogo) => context.Query<User>()
        .Where(f => f.ModerateResultLogo == (ModerateResults)moderateResultLogo);

    public static List<T> GetUsersLogo<T>(this IAppDbContext context, int moderateResultLogo) => [.. context.GetUsersLogo(moderateResultLogo).ProjectToType<T>()];

    /// <summary>
    /// Удаление Логотипа Юзера => модерация Админом
    /// Не соответвует законодательству
    /// ModerateResults.Unduly = 3
    /// </summary>
    public static bool DeleteUserLogo(this IAppDbContext context, int userId) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.UserLogoUrl, (string?)null)
            .SetProperty(p => p.ModerateResultLogo, ModerateResults.Unduly)) > 0;

    /// <summary>
    /// Утверждение Логотипа Юзера => модерация Админом       
    /// ModerateResults.Accepted = 1
    /// </summary>
    public static bool AccepUserLogo(this IAppDbContext context, int userId) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResultLogo, ModerateResults.Accepted)) > 0;

    /// <summary>
    /// До Утверждения Логотипа Юзера => модерация Админом  статус Отклонено     
    /// Declined = 2
    /// </summary>
    public static bool DeclinedUserLogo(this IAppDbContext context, int userId) => context.Query<User>()
        .Any(f => f.Id == userId && f.ModerateResultLogo == ModerateResults.Declined);

    /// <summary>
    /// Прочитать значение поля GenerateSessionID при входе в систему
    /// если == null то пользователь один раз сделал вход с одного устройства
    /// Проверка поля GenerateSessionID на == null при входе в систему
    /// </summary>
    public static string ReadGenerateSessionID(this IAppDbContext context, string email) => context.Query<User>()
        .FirstOrDefault(f => f.Email == email)
        ?.GenerateSessionId ?? "";

    public static bool ReadGenerateSessionIDEmail(this IAppDbContext context, string email, string generateSessionId) => context.Query<User>()
        .Any(f => f.Email == email && f.GenerateSessionId == generateSessionId);

    /// <summary>
    /// Удаление GenerateSessionID =>  при выходе ЮЗЕРА из системы
    /// и обнуление LastOnlineDate
    /// </summary>
    public static bool DeleteGenerateSession(this IAppDbContext context, int userId) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.GenerateSessionId, (string?)null)
            .SetProperty(p => p.LastOnlineDate, (DateTime?)null)) > 0;

    public static bool DeleteGenerateSession(this IAppDbContext context, string email) => context.Query<User>()
        .Where(w => w.Email == email)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.GenerateSessionId, (string?)null)
            .SetProperty(p => p.LastOnlineDate, (DateTime?)null)) > 0;

    /// <summary>
    /// записать данные о GenerateSessionID при усрешном входе в систему
    /// и времени входа в систему 
    /// </summary>
    public static bool UpDateGenerateSessionID(this IAppDbContext context, string email, string generateSessionID, DateTime LastOnlineDate) => context.Query<User>()
        .Where(w => w.Email == email)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.GenerateSessionId, generateSessionID)
            .SetProperty(p => p.LastOnlineDate, LastOnlineDate)) > 0;

    /// <summary>
    /// Проверка присутствия пользователя в системе по емайл
    /// </summary>
    [Obsolete]
    public static User GetUserIsSystem(this IAppDbContext context, string email) => context.GetUserByEmail(email);

    public static List<T> GetUsersGenerateSessionID<T>(this IAppDbContext context, int userId) => [.. context.GetUsersGenerateSessionID(userId).ProjectToType<T>()];

    public static IOrderedQueryable<User> GetUsersGenerateSessionID(this IAppDbContext context, int userId) => context.Query<User>()
        .Where(w => w.GenerateSessionId  != null && w.Id != userId)
        .OrderBy(o => o.ContactName);


    /// <summary>
    /// Обновление LastOnlineDate при каждом click Юзера на сайте
    /// </summary>
    public static bool UpdateLastOnlineDate(this IAppDbContext context, int userId, DateTime LastOnlineDate) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.LastOnlineDate, LastOnlineDate)) > 0;

    /// <summary>
    /// True Or False просмотр профиля другими пользователями
    /// </summary>
    public static bool UpdateUserCurrentCloseProfile(this IAppDbContext context, int userId, bool closeProfile) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.CloseProfile, closeProfile)) > 0;

    /// <summary>
    /// Разрешены ли Push уведомления 
    /// </summary>
    /// <param name="userId">ID пользователя</param>
    /// <param name="pushProfile">Разрешены ли Push уведомления </param>
    public static bool UpdateUserCurrentPushProfile(this IAppDbContext context, int userId, bool pushProfile) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.PushProfile, pushProfile)) > 0;

    ///// <summary>
    ///// отображать или нет информационное окно при входе на сайт
    ///// </summary>
    //public static bool UpdateShowInformationWindow(this IAppDbContext context, int userId, bool showInformationWindow) => context.Query<User>()
    //    .Where(w => w.Id == userId)
    //    .ExecuteUpdate(e => e
    //        .SetProperty(p => p.ShowInformationWindow, showInformationWindow)) > 0;

    public static bool UpdateEmailAlert(this IAppDbContext context, int userId, bool updateEmailAlert) => context.Query<User>()
        .Where(w => w.Id == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.EmailAlert, updateEmailAlert)) > 0;

    /// <summary>
    /// запрос на существование пользователя по Id в системе
    /// </summary>
    public static bool ExistenceUser(this IAppDbContext context, int userId) => context.Query<User>()
        .Any(w => w.Id == userId);


    /// <summary>
    /// запрос данных пользователей для СТР.диалоги и ОКНА диалогов миничата
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="moderateResultId"></param>
    /// <returns></returns>
    public static List<User> GetUsersForListDialogs(this IAppDbContext context, List<int>? ids = null,  int? moderateResultId = null)
    {
        var query = context.Query<User>();

        if (ids != null)
        {
            if (ids.Count != 0)
                query = query.Where(w => ids.Contains(w.Id));
            else
                return [];
        }

        if (moderateResultId.HasValue)
            query = query.Where(w => w.ModerateResult == (ModerateResults)moderateResultId);

        return [.. query];
    }


  

    /// <summary>
    /// Удаление пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен прерывания выполнения.</param>
    /// <returns></returns>
    /// <exception cref="Exception">Исключение при ошибке выполнения запроса к БД.</exception>
    public static async Task DeleteUser(this IAppDbContext context, int userId, CancellationToken cancellationToken) => await context.Query<User>()
        .Where(u => u.Id == userId)
        .ExecuteDeleteAsync(cancellationToken);

    //#region Partners

    ///// <summary>
    ///// Создание списка партнеров для их приглашения <br /> 
    ///// к закупке по объявлению <br /> 
    ///// условие отбора PartnerStatusId = PartnerStatus.Confirmed <br />
    ///// то есть только те партнеры у кого <br />
    ///// СТАТУС == Запрос (в Партнеры) подтвержден == 3
    ///// </summary>
    ///// <param name="userId">current User Id</param>
    ///// <returns>List User</returns>
    //public static List<T> GetPartners<T>(this IAppDbContext context, int userId) => [.. context
    //    .GetPartners(userId)
    //    .ProjectToType<T>()];

    ///// <summary>
    ///// здесь будет список партнеров без повторений, которые могут быть в таблице партнеров в БД <br />
    ///// условие отбора PartnerStatusId = 3: то есть только те клиенты у кого СТАТУС == Запрос (в Партнеры) подтвержден
    ///// </summary>
    ///// <param name="context"></param>
    ///// <param name="userId"></param>
    ///// <returns></returns>
    //public static IQueryable<User> GetPartners(this IAppDbContext context, int userId) =>
    //    context.Query<Partner>()
    //        .Where(w =>
    //            w.UserId == userId &&
    //            w.PartnerStatusId == (int)PartnerStatus.Confirmed &&
    //            !w.Client.Deleted)
    //        .Select(s => s.Client);

    //public static List<T> GetPartners<T>(this IAppDbContext context, int userId, int partnerStatusId) => [.. context
    //    .GetPartners(userId, partnerStatusId)
    //    .ProjectToType<T>()];

    //public static IQueryable<User> GetPartners(this IAppDbContext context, int userId, int partnerStatusId) =>
    //    context.Query<Partner>()
    //        .Where(w =>
    //            w.UserId == userId &&
    //            w.PartnerStatusId == partnerStatusId &&
    //            !w.Client.Deleted)
    //    .Select(s => s.Client);

    //public static IOrderedQueryable<User> GetPartners(this IAppDbContext context, int userId, string? name, string? inn, List<int>? groups)
    //{
    //    var query = context.Query<Partner>().Where(w => w.UserId == userId);

    //    query = query.Where(w => !w.User.Deleted);

    //    return query
    //        .Select(s => s.Client)
    //        .OrderBy(o => o.CompanyName);
    //}

    //public static List<UserViewModel> GetAllPartners(this IAppDbContext context, int userId)
    //{
    //    CancellationToken token = new CancellationToken();

    //    //исходящие
    //    var output = context.Query<Partner>().Where(w => w.UserId == userId && !w.User.Deleted);
    //    List<UserViewModel> output_users = [.. output.Select(s => s.Client).ProjectToType<UserViewModel>()];

    //    foreach (var up in output_users)
    //    {
    //        up.IsInvitation = false;//свойство фиксит направление
    //        up.PartnerStatusId = output.Where(p => p.ClientId == up.Id).FirstOrDefault().PartnerStatusId;
    //        up.PartnerStatus = (PartnerStatus)up.PartnerStatusId;
    //        up.IsBlacklisted = context.IsBlacklisted(userId, up.Id, token).Result;
    //        up.IsBlacklisting = context.IsBlacklisted(up.Id, userId, token).Result;
    //    }

    //    //входящие 
    //    var input = context.Query<Partner>().Where(w => w.ClientId == userId && !w.User.Deleted);
    //    List<UserViewModel> input_users = [.. input.Select(s => s.User).ProjectToType<UserViewModel>()];

    //    foreach (var ui in input_users)
    //    {
    //        ui.IsInvitation = true;
    //        ui.PartnerStatusId = input.Where(p => p.UserId == ui.Id).FirstOrDefault().PartnerStatusId;
    //        ui.PartnerStatus = (PartnerStatus)ui.PartnerStatusId;
    //        ui.IsBlacklisted = context.IsBlacklisted(userId, ui.Id, token).Result;
    //        ui.IsBlacklisting = context.IsBlacklisted(ui.Id, userId, token).Result;
    //    }

    //    List<UserViewModel> union = [];
    //    foreach (var ui in input_users) { union.Add(ui); }
    //    foreach (var up in output_users) { union.Add(up); }

    //    var distinct = union.GroupBy(x => x.Id).Select(y => y.First()).ToList();

    //    return distinct;
    //}
    //public static IOrderedQueryable<User> GetPartners(this IAppDbContext context, int userId, int partnerStatusId, List<int>? groups)
    //{
    //    var query = context.Query<Partner>().Where(w => w.UserId == userId);

    //    //if (groups is { Count: > 0 })
    //    //    //query = query.Where(w => w.User.PartnersToGroups.Any(pg => groups.Contains(pg.GroupId)));
    //    //     query = query.Where(w => w.User.Partners.Any(p => s.Contains(pg.GroupId)));           

    //    //List<int> IdSGroup = GroupsDAL.GetGroups(SM.CurrentUserId).Select(a => a.Id).ToList(); // все группы текущего пользователя
    //    //if (IdSGroup.Any() && IdSGroup.Count > 0)
    //    //{
    //    //    List<int> IdSGroupUser = PartnersToGroupsDAL.GetGroupsToUser(userId).ToList(); // все группы партнера
    //    //    List<int> result = IdSGroup.Intersect(IdSGroupUser).ToList();

    //    query = query.Where(w => !w.User.Deleted);
    //    if (partnerStatusId > 0) query = query.Where(w => w.PartnerStatusId == partnerStatusId);
    //    return query
    //        .Select(s => s.Client)
    //        .OrderBy(o => o.CompanyName);
    //}

    //public static List<UserViewModel> findCompanies(this IAppDbContext context, int userId, string? name, string? inn, List<int>? exclud)
    //{
    //    var users = context.Query<User>()
    //    .Where(w => !w.Deleted && w.Id != userId && w.ModerateResult == ModerateResults.Accepted)
    //    .Where(w => EF.Functions.Like(w.Inn, $"%{inn}%"))
    //    .Where(w => EF.Functions.Like(w.CompanyName, $"%{name}%"))
    //    .Where(w => !exclud.Contains(w.Id))
    //    .OrderBy(e => e.CompanyName)
    //    .ProjectToType<UserViewModel>().ToList();

    //    foreach (var u in users)
    //    {
    //        u.IsBlacklisting = context.IsBlacklisted(u.Id, userId, new CancellationToken()).Result;
    //    }

    //    var blackList = context.Query<UserBlackList>().Where(b => b.UserId == userId);
    //    foreach (var b in blackList)
    //    {
    //        var user = users.FirstOrDefault(u => u.Id == b.BlacklistedId);
    //        if (user != null) user.IsBlacklisted = true;
    //    }

    //    return users;
    //}

    //#endregion

    //#region Создать спсиок парнеров для чата 
    //public static List<User> GetChatPartners(this IAppDbContext context, int userId, int partnerStatusId) =>
    //   [.. context.Query<Partner>()
    //       .Where(w => w.UserId == userId
    //       && w.PartnerStatusId == partnerStatusId
    //       && !w.Client.Deleted)
    //   .Select(s => s.Client)];
    //#endregion
}

/*
 * 
 Метод перегрузки в C#
 aspdotnethelp.com/method-overloading-in-csharp/
 
 */