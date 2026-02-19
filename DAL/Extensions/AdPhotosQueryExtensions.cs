using Mapster;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class PhotosQueryExtensions
{
    
    /// <summary>
    /// Список ФОТО Объявления <br/>
    /// ID объявления <br/>
    /// </summary>
    /// <param name="adId">ID объявления</param>
    /// <returns>List<Photo></returns>
    public static List<PhotoViewModel> GetPhotoAd(this IAppDbContext context, int adId) => [.. context.Query<Photo>()
        .Include(w => w.User)
        .Where(w => w.AdId == adId)
        .ProjectToType<PhotoViewModel>()];

    /// <summary>
    /// Список ФОТО Объявления для просмотра опеределенного СТАТУСА ФОТО <br/>
    /// ID объявления <br/>
    /// Указанный fileStatus
    /// </summary>
    /// <param name="adId">ID объявления</param>
    /// <param name="fileStatus">Указанный fileStatus</param>
    /// <returns></returns>
    public static List<PhotoViewModel> GetPhotoFileStatus(this IAppDbContext context, int adId, int fileStatus) => [.. context.Query<Photo>()
        .Where(w => w.AdId == adId && (int)w.FileStatus == fileStatus)
        .ProjectToType<PhotoViewModel>()];

    public static List<PhotoViewModel> GetCompanyLogoGroup(this IAppDbContext context, int? userId = null, List<int>? userIds = null)
    {
        var query = context.Query<Photo>().Where(w => w.PhotoType == PhotoTypes.CompanyLogo);

        if (userId.HasValue)
            query = query.Where(w => w.UserId == userId);

        if (userIds != null && userIds.Count != 0)
            query = query.Where(w => userIds.Contains((int)w.UserId));

        return [.. query.ProjectToType<PhotoViewModel>()];
    }

    public static List<T> GetPhotos<T>(
        this IAppDbContext context,
        int fileStatus,
        int? adId = null,
        List<int>? adIds = null,
        List<int>? userIds = null,
        bool? isMain = null
    ) => [.. context.GetPhotos(fileStatus,
        adId,
        adIds,
        userIds,
        isMain).ProjectToType<T>()];

    public static IQueryable<Photo> GetPhotos(
        this IAppDbContext context,
        int fileStatus,
        int? adId = null,
        List<int>? adIds = null,
        List<int>? userIds = null,
        bool? isMain = null
    )
    {
        var query = context.Query<Photo>();
        if (adId.HasValue)
            query = query.Where(w => w.AdId == adId && (int)w.FileStatus != fileStatus);

        if (adIds != null
            && adIds.Count != 0
            && userIds != null
            && userIds.Count != 0)
            query = query.Where(w => adIds.Contains(w.AdId.Value) || userIds.Contains((int)w.UserId));
        else if (adIds != null
            && adIds.Count != 0)
            query = query.Where(w => adIds.Contains(w.AdId.Value));
        else if (userIds != null
            && userIds.Count != 0)
            query = query.Where(w => userIds.Contains((int)w.UserId));

        if (isMain.HasValue)
            query = query.Where(w => w.IsMain == isMain);

       
        return query;
    }
}