using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserBuyerQueryExtensions
{
    // Добавление нового Юзера Покупателя
    public static int AddUserBuyer(this IAppDbContext context, UserBuyer userBuyer) => context.Store(userBuyer).Id;

    // Обновление данных ЮзераПокупателя
    public static bool UpdateUserBuyer(this IAppDbContext context, UserBuyer userBuyer) => context.UpdateVm(userBuyer);

    /// <summary>
    /// Проверка емайл Юзера Покупателя на уникальное значение
    /// </summary>
    /// <param name="email">string email</param>
    /// <returns>false или true</returns>
    public static bool GetUniqueEmail(this IAppDbContext context, string email, bool potentialClient, string idProduct, int? idRegion = null) => context.Query<UserBuyer>()
        .Any(w => w.Email == email && w.PotentialClient == potentialClient && w.ProductCategoriesIdxS == idProduct && w.RegionId == idRegion);

    /// <summary>
    /// Проверка емайл Юзера Потенциального Клиента на уникальное значение
    /// </summary>
    /// <param name="email">string email</param>
    /// <returns>false или true</returns>
    public static bool UniqueEmailPC(this IAppDbContext context, string email, bool potentialClient) => context.Query<UserBuyer>()
        .Any(w => w.Email == email && w.PotentialClient == potentialClient);

    /// <summary>
    /// Отображения списка Емайл UserBuyer по ID региона
    /// </summary>
    /// <param name="idRegion"></param>
    /// <param name="isDeleted">True OR False</param>
    /// <param name="potentialClient">True OR False</param>
    /// <returns>List<UserBuyer></returns>
    public static List<UserBuyer> GetListUserBuyersOfRegion(this IAppDbContext context, int idRegion, bool isDeleted, bool potentialClient) => context.Query<UserBuyer>()
        .Where(w => w.RegionId == idRegion && w.IsDeleted == isDeleted && w.PotentialClient == potentialClient)
        .OrderBy(e => e.Email)
        .ToList();

    // обновление данных ЮзераПокупателя

    public static bool UpdateUserBuyer(this IAppDbContext context, int id, bool deleted) => context.Query<UserBuyer>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Token, string.Empty)
            .SetProperty(p => p.IsDeleted, deleted)
            .SetProperty(p => p.DeletedDate, DateTime.UtcNow)) > 0;

    // обновление данных по Token 
    public static bool UpdateTokenUserBuyer(this IAppDbContext context, string email, string token, bool potentialclient) => context.Query<UserBuyer>()
        .Where(w => w.Email == email && w.PotentialClient == potentialclient)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Token, token)) > 0;

    // Отображения UserBuyer по Token
    public static UserBuyer? GetUserBuyerToken(this IAppDbContext context, string token) => context.Query<UserBuyer>()
        .FirstOrDefault(f => f.Token == token);

    /// <summary>
    /// обновление данных по Email <br />
    /// True == отписаться <br />
    /// False == подписаться (то есть вернуть клиента назад в рассылку) 
    /// </summary>
    /// <param name="email">Email покупателя металлолома</param>
    /// <param name="isDeleted">bool True OR False</param>
    /// <param name="potentialclient">bool True OR False</param>
    /// <returns></returns>
    public static bool UpdateEmailUserBuyer(this IAppDbContext context, string email, bool isDeleted, bool potentialclient) => context.Query<UserBuyer>()
        .Where(w => w.Email == email && w.PotentialClient == potentialclient)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Token, string.Empty)
            .SetProperty(p => p.IsDeleted, isDeleted)
            .SetProperty(e => e.DeletedDate, DateTime.UtcNow)) > 0;

    /// <summary>
    /// Все емайл адреса выбранного региона перевести в статус УДАЛЕНЫ <br />
    /// deleted == TRUE == включены в рассылку <br />
    /// deleted == FALSE == исключены из рассылки
    /// </summary>
    /// <param name="ids">Список Id емайл адресов</param>
    /// <param name="deleted">deleted == TRUE or FALSE</param>
    public static bool ClearAllEmail(this IAppDbContext context, List<int> ids, bool deleted) => context.Query<UserBuyer>()
        .Where(w => ids.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsDeleted, deleted)
            .SetProperty(p => p.Token, string.Empty)
            .SetProperty(p => p.DeletedDate, DateTime.UtcNow)) > 0;

    public static List<UserBuyer> GetListUserBuyersOfRegionOfProduct(this IAppDbContext context, int idRegion, bool isDeleted, bool potentialClient, string idProduct) => context.Query<UserBuyer>()
        .Where(w => w.RegionId == idRegion && w.IsDeleted == isDeleted && w.PotentialClient == potentialClient && w.ProductCategoriesIdxS == idProduct)
        .OrderBy(e => e.Email)
        .ToList();


    /// <summary>
    /// получить данные на одного UserBuyer potentialClient == true <br />
    /// по его email
    /// </summary>
    /// <param name="email">email</param>
    /// <param name="potentialClient">True</param>
    /// <returns>UserBuyer userBuyer</returns>
    public static UserBuyer GetUserBuyersEmail(this IAppDbContext context, string email, bool potentialClient) => context.Query<UserBuyer>()
        .FirstOrDefault(w => w.Email == email && w.PotentialClient == potentialClient);

    // Отображения UserBuyer по Email только для потенциальных клиентов

    public static UserBuyer UserBuyerPC(this IAppDbContext context, string email) => context.Query<UserBuyer>()
        .FirstOrDefault(w => w.Email == email && w.PotentialClient);

    /// <summary>
    /// Удаление  Потенциального клиента
    /// </summary>
    /// <param name="id">ID Потенциального клиента</param>
    /// <returns>True OR False</returns>
    public static bool DeleteUserBuyer(this IAppDbContext context, int id) => context.Query<UserBuyer>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}