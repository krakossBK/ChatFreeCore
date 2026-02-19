using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class TickerQueryExtensions
{
    public static IQueryable<Ticker> GetTickers(this IAppDbContext context) => context.Query<Ticker>();

    public static Ticker? GetTicker(this IAppDbContext context, string name) => context.Query<Ticker>()
        .FirstOrDefault(f => f.Name == name);

    public static Ticker? GetTicker(this IAppDbContext context, int id) => context.Query<Ticker>()
        .FirstOrDefault(f => f.Id == id);

    public static bool UpdateTicker(this IAppDbContext context, int id, decimal lastQuote, DateTime lastQuoteDate) => context.Query<Ticker>()
        .Where(w => w.Id == id)
        .ExecuteUpdate(e => e
            .SetProperty(p => p.LastQuote, lastQuote)
            .SetProperty(p => p.LastQuoteDate, lastQuoteDate)) > 0;

    public static bool DeleteTicker(this IAppDbContext context, int id) => context.Query<Ticker>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}