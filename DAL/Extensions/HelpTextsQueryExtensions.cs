using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class HelpTextsQueryExtensions
{
    public static HelpText? GetHelpText(this IAppDbContext context, int id) => context.Query<HelpText>()
        .FirstOrDefault(f => f.Id == id);

    public static List<HelpText> GetHelpTexts(this IAppDbContext context, int? helpSectionId = null) =>
        context.Query<HelpText>()
            .Where(w => helpSectionId == null || w.HelpSectionId == helpSectionId)
            .ToList();

    public static bool AddHelpText(this IAppDbContext context, HelpText helpText) =>
        context.Store(helpText).Id > 0;

    public static bool UpdateHelpText(this IAppDbContext context, HelpText helpText) =>
        context.UpdateVm(helpText);

    public static bool DeleteHelpText(this IAppDbContext context, int id) => context.Query<HelpText>()
        .Where(f => f.Id == id)
        .ExecuteDelete() > 0;
}