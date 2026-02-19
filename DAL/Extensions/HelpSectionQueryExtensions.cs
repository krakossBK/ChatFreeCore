using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class HelpSectionQueryExtensions
{
    public static HelpSection? GetHelpSection(this IAppDbContext context, int id) => context.Query<HelpSection>()
        .Include(e => e.HelpTexts)
        .FirstOrDefault(x => x.Id == id);

    public static List<HelpSection> GetHelpSections(this IAppDbContext context) => context.Query<HelpSection>()
        .Include(e => e.HelpTexts)
        .ToList();

    public static bool AddHelpSection(this IAppDbContext context, HelpSection helpSection) => context.Store(helpSection).Id > 0;

    public static bool UpdateHelpSection(this IAppDbContext context, HelpSection helpSection) => context.Query<HelpSection>()
        .Where(w => w.Id == helpSection.Id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.Name, helpSection.Name)
            .SetProperty(p => p.Sort, helpSection.Sort)) > 0;

    public static bool DeleteHelpSection(this IAppDbContext context, int id) => context.Query<HelpSection>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}