using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class ImageSliderQueryExtensions
{
    // Получение данных о всех Image из таблицы ImageSlider
    public static List<ImageSlider> GetImageSlider(this IAppDbContext context) => context.Query<ImageSlider>()
        .OrderBy(o => o.TypesSlider)
        .ToList();


    // Получение данных о images по определенному TypesSlider

    public static List<ImageSlider> GetImageSliderTypesSlider(this IAppDbContext context, int typesSlider) => context.Query<ImageSlider>()
        .Where(w => w.TypesSlider == typesSlider)
        .ToList();

    // Получение данных о Конкретном Image
    public static ImageSlider? GetImageSliderID(this IAppDbContext context, int id) => context.Query<ImageSlider>()
        .FirstOrDefault(w => w.Id == id);

    // Добавление нового Image
    public static bool AddImageSlider(this IAppDbContext context, ImageSlider imageslider) => context.Store(imageslider).Id > 0;

    // Изменение Images

    public static bool UpdateImageSlider(this IAppDbContext context, ImageSlider imageslider) => context.UpdateVm(imageslider);

    // Удаление Images

    public static bool DeleteImageSlider(this IAppDbContext context, int id) => context.Query<ImageSlider>()
        .Where(w => w.Id == id).ExecuteDelete() > 0;

    // Удаление Всё Images

    public static bool DeleteImageSliderAll(this IAppDbContext context) => context.Query<ImageSlider>().ExecuteDelete() > 0;
}