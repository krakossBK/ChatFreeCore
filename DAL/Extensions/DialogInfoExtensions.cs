using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class DialogInfoExtensions
{
    public static DialogInfo? GetDialogInfo(this IAppDbContext context, int userId, int roomId) => context.Query<DialogInfo>()
        .FirstOrDefault(w => w.UserId == userId && w.RoomId == roomId);

    public static List<DialogInfo> GetDialogInfos(this IAppDbContext context, int userId) => context.Query<DialogInfo>()
        .Where(w => w.UserId == userId)
        .ToList();

    public static int AddDialogInfo(this IAppDbContext context, DialogInfo dialogInfo) => context.Store(dialogInfo).Id;

    public static bool UpdateDialogInfo(this IAppDbContext context, DialogInfo dialogInfo) => context.Query<DialogInfo>()
        .Where(w => w.Id == dialogInfo.Id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ShowMessagesFromId, dialogInfo.ShowMessagesFromId)) > 0;

    public static bool DeleteDialogInfo(this IAppDbContext context, int id) => context.Query<DialogInfo>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}