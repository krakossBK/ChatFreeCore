using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class FileQueryExtensions
{
    public static UserFile? GetFile(this IAppDbContext context, int id) => context.Query<UserFile>()
        .FirstOrDefault(w => w.Id == id);

    public static List<UserFile> GetFiles(this IAppDbContext context, int userId) => [.. context.Query<UserFile>().Where(w => w.UserId == userId)];

    public static List<UserFile> GetFiles(this IAppDbContext context, List<int>? userIds = null, List<int>? messageIds = null) => [.. context.Query<UserFile>()
        .Where(w => userIds == null || userIds.Contains(w.UserId))
        .Where(w => messageIds == null || messageIds.Contains(w.MessageId))];

    public static List<UserFile> GetFilesForModerate(this IAppDbContext context) => [.. context.Query<UserFile>().Where(w => w.ModerateResult == ModerateResults.NotChecked)];

    /// <summary>
    /// запись в таблицу Files данных нового файла
    /// </summary>
    /// <param name="context">_appDbContext</param>
    /// <param name="file">file</param>
    /// <returns>Id новой записи </returns>
    public static int AddFile(this IAppDbContext context, UserFile file) => context.Store(file).Id;

    /// <summary>
    /// запись в таблицу Files данных новых файлов
    /// </summary>
    /// <param name="context">_appDbContext</param>
    /// <param name="files">files</param>
    /// <returns>сумма Id записанных в dbo.Files новых файлов</returns>
    public static int AddFiles(this IAppDbContext context, List<UserFile> files) => files.Sum(file => context.Store(file).Id > 0 ? 1 : 0);

    public static bool DeleteFile(this IAppDbContext context, int id) => context.Query<UserFile>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;

    public static void UpdateModerateResult(this IAppDbContext context, int id, int moderateResult) => context.Query<UserFile>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResult, (ModerateResults)moderateResult)
            .SetProperty(p => p.Changed, C.MoscowDateTime));
}