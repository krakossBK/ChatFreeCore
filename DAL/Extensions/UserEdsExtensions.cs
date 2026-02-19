using ChatFreeCore.Models.Entities.Eds;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class UserEdsExtensions
{
    public static bool HasCertificate(this IAppDbContext context, string thumbprint) => context.Query<Cert>()
        .Any(a => a.Thumbprint == thumbprint);

    public static bool HasCertificate(this IAppDbContext context, string thumbprint, int userId) => context.Query<UserCert>()
        .Any(a => a.Thumbprint == thumbprint && a.UserId == userId);

    public static void CertificateAddToUser(this IAppDbContext context, string thumbprint, int userId)
        => context.Store(new UserCert { Thumbprint = thumbprint, UserId = userId });

    public static int CertificateRemoveFromUser(this IAppDbContext context,
                                                string thumbprint,
                                                int userId) => context.Query<UserCert>()
        .Where(w => w.UserId == userId
        && w.Thumbprint == thumbprint)
        .ExecuteDelete();

    public static bool UserHasM4d(this IAppDbContext context, int userId, string thumbprint, string number, string innFrom, string innTo) => context.Query<UserPoa>()
        .Any(a =>
            a.UserId == userId &&
            a.Thumbprint == thumbprint &&
            a.Number == number &&
            a.PrincipalInn == innFrom &&
            a.TrustedPersonInn == innTo);

    public static void AuthorityRemoveFromUser(this IAppDbContext context, string thumbprint, int userId) => context.Query<UserPoa>()
        .Where(w => w.Thumbprint == thumbprint && w.UserId == userId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsDeleted, true));
    
    public static void AuthoritySetStatus(this IAppDbContext context, int id, AuthorityStatus status) => context.Query<UserPoa>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Status, status));
}