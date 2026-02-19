using ChatFreeCore.Models.Entities;

namespace ChatFreeCore.DAL.Extensions;

public static class UsersUnregisteredQueryExtensions
{
    public static (bool isUniq, bool isDeleted) IsUserUniq(this IAppDbContext context, string email, string inn, string ogrn)
    {
        var users = context
            .Query<User>()
            .Where(w => w.Email == email || w.Inn == inn || w.Ogrn == ogrn)
            .Select(s => new { s.Id, s.Deleted })
            .ToList();

        return (!users.Any(), users.Exists(s => s.Deleted));
    }

    public static int AddModeration(this IAppDbContext context, UserModeration userModeration) => context.Store(userModeration).Id;
}