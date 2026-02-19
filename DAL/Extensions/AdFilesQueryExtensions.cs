using Mapster;
using ChatFreeCore.AppCode;
using ChatFreeCore.Models;
using ChatFreeCore.Models.Entities;
using ChatFreeCore.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class AdFilesQueryExtensions
{
    public static List<AdFileViewModel> GetOfferFiles(this IAppDbContext context, int offerId) => [.. context.Query<AdFile>()
        .Where(w => w.OfferId == offerId)
        .Select(s => s.Adapt<AdFileViewModel>())];

    public static int AddOfferFile(this IAppDbContext context, AdFile file) => context.Store(file).Id;

    /// <summary>
    /// Изменение Статуса (Удаление) файлов  при редактировании объявления по GuidName
    /// назначение признака FileStatus
    /// при удалении или добавлении файлов
    /// только для редактирования Объявления
    /// ИЛИ присвоить статус фактический, действительный файл ActualFile = 0
    /// так как не была нажата кнопка СОХРАНИТЬ И ОПУБЛИКОВАТЬ
    /// то есть вернуть их назад 
    /// </summary>
    /// <param name="guidName">GUID имя файла </param>
    /// <param name="fileStatus">Статус файла</param>
    public static bool SetFileStatusByGuidName(this IAppDbContext context, string guidName, FileStatuses fileStatus) => context.Query<AdFile>()
        .Where(w => w.GuidName == guidName)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.FileStatus, fileStatus)) > 0;

    public static bool SetFileStatusById(this IAppDbContext context, int id, FileStatuses fileStatus) => context.Query<AdFile>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.FileStatus, fileStatus)) > 0;

    public static AdFileViewModel? GetAdFile(this IAppDbContext context, int id) => context.Query<AdFile>()
        .Select(s => s.Adapt<AdFileViewModel>()).SingleOrDefault(f => f.Id == id);

    public static AdFileViewModel? GetAdFileByGuidName(this IAppDbContext context, string guidName) => context.Query<AdFile>()
        .Where(f => f.GuidName == guidName)
        .Select(s => s.Adapt<AdFileViewModel>())
        .SingleOrDefault();

    /// <summary>
    /// Сумма FileSize всех файлов одного объявления
    /// </summary>
    /// <param name="adId">Id объявления </param>
    /// <param name="fileStatus">Id статуса документа</param>
    /// <returns> ЧИСЛО </returns>
    public static long SumFileSizeAdId(this IAppDbContext context, int adId, int fileStatus) => context.Query<AdFile>()
        .Where(w => w.AdId == adId && (int)w.FileStatus == fileStatus)
        .Sum(s => s.FileSize);

    public static long SumFileSizeAdId(this IAppDbContext context, int adId) => context.Query<AdFile>()
        .Where(w => w.AdId == adId)
        .Sum(s => s.FileSize);

    public static AdFile? GetAdFileGuidName(this IAppDbContext context, string guidName) => context.Query<AdFile>()
        .FirstOrDefault(w => w.GuidName == guidName);


    /// <summary>
    /// Удаление записи о всех файлах в таблице dbo.AdFiles для adId bool DeleteAdFileForAdId(int adId)
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <returns>true OR false</returns>
    /// <exception cref="Exception"></exception>
    public static bool DeleteAdFileForAdId(this IAppDbContext context, int adId, int? offerId = 0) => context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId)
        .ExecuteDelete() > 0;

 
    /// <summary>
    /// Получение данных на все файлы ОДНОГО Объявления 
    /// </summary>
    /// <param name="adId">ID объявления </param>
    /// <returns>List<AdFileViewModel> спсиок файлов</returns>
    /// <exception cref="Exception"></exception>
    public static List<AdFileViewModel> GetAdFiles(this IAppDbContext context, int adId) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId)
        .Select(s => s.Adapt<AdFileViewModel>())];

    /// <summary>
    /// Получение данных одного файла по имени и номеру Объявления
    /// </summary>
    /// <param name="adId"></param>
    /// <param name="adFileName"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static AdFileViewModel? GetAdFileInFolder(this IAppDbContext context, int adId, string adFileName) => context.Query<AdFile>()
        .Select(s => s.Adapt<AdFileViewModel>()).FirstOrDefault(w => w.AdId == adId && $"{w.Name}.{w.Extension}" == adFileName);

    /// <summary>
    /// Подготовка списка документов Объявления для просмотра по определенному статусу
    /// </summary>
    public static List<AdFileViewModel> GetAdFilesStatus(this IAppDbContext context, int adId, int fileStatus) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.FileSize == fileStatus && w.OfferId == 0)
        .Select(s => s.Adapt<AdFileViewModel>())];

    /// <summary>
    /// Подготовка списка документов Объявления для просмотра БЕЗ опеределенного СТАТУСА Документов,
    /// </summary>
    public static List<AdFileViewModel> GetAdFilesWithOutStatus(this IAppDbContext context, int adId, int fileStatus) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.FileSize != fileStatus && w.OfferId == 0)
        .Select(s => s.Adapt<AdFileViewModel>())];

    /// <summary>
    /// Изменение статуса файлов ОБЩИМ списком по полученным IdS
    /// </summary>
    public static bool UpdateFileStatusAdFiles(this IAppDbContext context, List<int> IdS, int fileStatus) => context.Query<AdFile>()
        .Where(w => IdS.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.FileStatus, (FileStatuses)fileStatus)) > 0;

    public static int AddAdFile(this IAppDbContext context, AdFile file) => context.Store(file).Id;

    /// <summary>
    /// Добавление файлов Документов Списком
    /// </summary>
    public static int AddAdFiles(this IAppDbContext context, List<AdFile> files) =>
        files.Sum(file => context.Store(file).Id > 0 ? 1 : 0);

    /// <summary>
    /// Удаление записи о файле по ID
    /// </summary>
    public static bool DeleteAdFileID(this IAppDbContext context, int id) => context.Query<AdFile>()
        .Where(w => w.Id == id).ExecuteDelete() > 0;

    /// Удаление записи о файле по string guidName
    public static bool DeleteAdFileGuidName(this IAppDbContext context, string guidName) => context.Query<AdFile>()
        .Where(w => w.GuidName == guidName).ExecuteDelete() > 0;

    /// <summary>
    /// Удаление файлов ОБЩИМ списком по полученным IdS (List<int> IdS)
    /// </summary>
    public static bool DeleteAdFiles(this IAppDbContext context, List<int> IdS) => context.Query<AdFile>()
        .Where(w => IdS.Contains(w.Id))
        .ExecuteDelete() > 0;

    /// <summary>
    /// Удаление  файло ОБЩИМ списком по полученным IdS при удалении Объявления <br />
    /// для определенного статуса
    /// </summary>
    /// <param name="context"></param>
    /// <param name="IdS">IdS</param>
    /// <param name="fileStatus">fileStatus</param>
    /// <returns>true OR false</returns>
    public static bool DeleteAdFiles(this IAppDbContext context, List<int> IdS, int fileStatus) => context.Query<AdFile>()
        .Where(w => IdS.Contains(w.Id) && (int)w.FileStatus == fileStatus)
        .ExecuteDelete() > 0;

    /// <summary>
    /// Подготовка списка файлов для модерации
    /// </summary>
    public static List<AdFile> GetAdFilesForModerate(this IAppDbContext context) => [.. context.Query<AdFile>()
        .Where(w => w.ModerateResult == ModerateResults.NotChecked)];

    /// <summary>
    /// Обновление результата модерации
    /// </summary>
    public static void UpdateModerateResultAdFile(this IAppDbContext context, int id, int moderateResult) => context.Query<AdFile>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.ModerateResult, (ModerateResults)moderateResult)
            .SetProperty(p => p.Changed, C.MoscowDateTime));

    /// <summary>
    /// Получение данных одного файла по имени и номеру Объявления и ИД Юзера (по предложению)
    /// </summary>
    /// <param name="adId">номеру Объявления</param>
    /// <param name="offerId">ИД Юзера (по предложению)</param>
    /// <param name="adFileName">по имени</param>
    /// <returns></returns>
    public static AdFileViewModel GetAdOfferFileInFolder(this IAppDbContext context, int adId, int offerId, string adFileName) => context.Query<AdFile>()
        .Select(s => s.Adapt<AdFileViewModel>())
        .FirstOrDefault(w => w.AdId == adId && w.OfferId == offerId && $"{w.Name}.{w.Extension}" == adFileName);

    /// <summary>
    /// Подготовка списка документов Предложения по Объявлению для просмотра по определенному статусу
    /// </summary>
    public static List<AdFileViewModel> GetAdOfferFilesStatus(this IAppDbContext context, int adId, int offerId, int fileStatus) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId && w.FileStatus == (FileStatuses)fileStatus)
        .Select(s => s.Adapt<AdFileViewModel>())];

    /// <summary>
    /// Подготовка списка документов  Предложения по Объявлению для просмотра БЕЗ опеределенного СТАТУСА Документов,
    /// </summary>
    public static List<AdFileViewModel> GetOfferFilesWithOutStatus(this IAppDbContext context, int adId, int offerId, int fileStatus) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId && w.FileStatus != (FileStatuses)fileStatus)
        .Select(s => s.Adapt<AdFileViewModel>())];

    /// <summary>
    /// Получение данных на все файлы ОДНОГО Предложения по Объявлению при первоначальном размещении Предложения конкретным пользователем
    /// </summary>
    public static List<AdFileViewModel> GetOfferFiles(this IAppDbContext context, int userId, int adId, int offerId) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId && w.UserId == userId)
        .Select(s => s.Adapt<AdFileViewModel>())];


    /// <summary>
    /// Получение данных на все файлы ОДНОГО Предложения по Объявлению при просмотре Предложения
    /// </summary>
    public static List<AdFileViewModel> GetOfferFilesShow(this IAppDbContext context, int adId, int offerId) => [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId)
        .Select(s => s.Adapt<AdFileViewModel>())];

    /// <summary>
    /// Подготовка списка документов Предложения для просмотра по определенному статусу
    /// </summary>
    /// <param name="adId">Id Объявления</param>
    /// <param name="fileStatus">int Статус файла</param>
    /// <param name="offerId">Id Предложения</param>
    /// <param name="userId">Id Пользователя расместившего Предложение</param>
    /// <returns>List<AdFile></returns>
    public static List<AdFile> GetOfferFilesStatus(this IAppDbContext context, int adId, int fileStatus, int offerId, int userId)
    {
        List<AdFile> aoff = [.. context.Query<AdFile>()
        .Where(w => w.AdId == adId 
        && w.OfferId == offerId 
        && w.UserId == userId 
        && w.FileStatus == (FileStatuses)fileStatus)];

        return aoff;
    }

    /// Изменение статуса файлов Предложения ОБЩИМ списком по полученным IdS
    public static bool UpdateFileStatusOfferFiles(this IAppDbContext context, List<int> IdS, int fileStatus, int offerId) => context.Query<AdFile>()
        .Where(w => IdS.Contains(w.Id))
        .ExecuteUpdate(e => e
            .SetProperty(p => p.FileStatus, (FileStatuses)fileStatus)
            .SetProperty(p => p.OfferId, offerId)) > 0;


    public static IQueryable<AdFileViewModel> GetOfferFiles(this IAppDbContext context, int adId, int offerId, string fileName) => context.Query<AdFile>()
        .Where(w => w.AdId == adId && w.OfferId == offerId && w.Name == fileName)
        .Select(s => s.Adapt<AdFileViewModel>())
        .AsNoTracking();

    public static IQueryable<FileSign> GetAdFileSignsFor(this IAppDbContext context, int[] fileIds) => context.Query<FileSign>()
        .Include(e => e.Cert)
        //.Include(e => e.M4d)
        .Where(w => fileIds.Contains(w.FileId) && w.Type == FileSignType.AdFile);

    public static Task<int> DeleteFileSings(this IAppDbContext context, int[] ids) => context.Query<FileSign>()
        .Where(w => ids.Contains(w.Id) && w.Type == FileSignType.AdFile)
        .ExecuteDeleteAsync();

    public static Task<FileSign?> GetFileSign(this IAppDbContext context, int id) => context.Query<FileSign>()
        .FirstOrDefaultAsync(w => w.Id == id);
}