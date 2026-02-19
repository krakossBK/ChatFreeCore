using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace ChatFreeCore.DAL.Extensions;

public static class PhotoQueryExtensions
{
    public static List<Photo> GetAdPhotos(this IAppDbContext context, int adId) => [.. context.Query<Photo>()
        .Where(p => p.AdId == adId)
        .OrderByDescending(p => p.IsMain)];

    public static PhotoViewModel? GetPhotoByGuidName(this IAppDbContext context, string guidName) => context.Query<Photo>()
    .Where(p => Convert.ToString(p.GroupId) == guidName)
    .Select(s => s.Adapt<PhotoViewModel>())
    .SingleOrDefault();

    public static List<PhotoViewModel> GetAdPhotosVM(this IAppDbContext context, int adId) => [.. context.Query<Photo>()
        .Where(p => p.AdId == adId)
        .OrderByDescending(p => p.IsMain)
        .Select(s => s.Adapt<PhotoViewModel>())];


    public static Photo? GetPhoto(this IAppDbContext context, int id) => context.Query<Photo>().FirstOrDefault(w => w.Id == id);

    public static List<Photo> GetPhotosForModerate(this IAppDbContext context) => [.. context.Query<Photo>()
        .Where(w => w.ModerateResult == ModerateResults.NotChecked)];

    public static int AddPhoto(this IAppDbContext context, Photo photo) => context.Store(photo).Id;

    public static bool DeletePhotoGroup(this IAppDbContext context, Guid groupId) => context.Query<Photo>()
        .Where(p => p.GroupId == groupId).ExecuteDelete() > 0;

    public static void UpdateModerateResult(this IAppDbContext context, Guid groupId, ModerateResults moderateResult) => context.Query<Photo>()
        .Where(w => w.GroupId == groupId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResult, moderateResult)
            .SetProperty(p => p.Changed, C.MoscowDateTime));

    public static void UpdateSize(this IAppDbContext context, int photoId, int width, int height) => context.Query<Photo>()
        .Where(w => w.Id == photoId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Width, width)
            .SetProperty(p => p.Height, height)
            .SetProperty(p => p.Changed, C.MoscowDateTime));

    public static void UpdateIsMainGroup(this IAppDbContext context, Guid groupId, bool isMain) => context.Query<Photo>()
        .Where(w => w.GroupId == groupId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsMain, isMain));


    // Обновить статус ФОТО
    public static bool SetFileStatusPhoto(this IAppDbContext context, Guid groupId, FileStatuses fileStatus) => context.Query<Photo>()
        .Where(w => w.GroupId == groupId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.FileStatus,  fileStatus)
            .SetProperty(f => f.Changed, C.MoscowDateTime)) > 0;

    public static void UpdateFileStatusPhoto(this IAppDbContext context, Guid groupId, int fileStatus) => context.Query<Photo>()
        .Where(w => w.GroupId == groupId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.FileStatus, (FileStatuses)fileStatus)
            .SetProperty(f => f.Changed, C.MoscowDateTime));


    // Изменение статуса ФОТО ОБЩИМ списком по полученным IdS
    public static bool UpdateFileStatusPhotos(this IAppDbContext context, List<int> IdS, FileStatuses fileStatus)
    {
        var i = IdS.Sum(id => context.Query<Photo>()
            .Where(w => w.Id == id)
            .ExecuteUpdate(e => e
                .SetProperty(p => p.FileStatus, fileStatus)
                .SetProperty(f => f.Changed, C.MoscowDateTime)));

        return i > 0;
    }

    // Удаление ФОТО ОБЩИМ списком по полученным IdS при удалении Объявления
    public static bool DeletePhotosAds(this IAppDbContext context, List<int> IdS) => context.Query<Photo>()
        .Where(w => IdS.Contains(w.Id))
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удалить признак главного фото у всех фотографий
    /// </summary>
    /// <param name="adId">Id Объявления </param>
    public static void DeleteIsMainAd(this IAppDbContext context, int adId) => context.Query<Photo>()
        .Where(w => w.AdId == adId)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.IsMain, false));

    // Получить данные о ФОТО по его FileNameWithExtension

    /// <summary>
    /// Получить данные о ФОТО по его FileNameWithExtension
    /// </summary>
    /// <param name="fileNameWithExtension">fileNameWithExtension ->> c5f629b890.jpg</param>
    /// <returns>Photo</returns>
    /// <exception cref="Exception"></exception>
    public static Photo? GetPhotoFileNameWithExtension(this IAppDbContext context, string fileNameWithExtension) => context.Query<Photo>()
        .FirstOrDefault(w => w.FileNameWithExtension == fileNameWithExtension);
}