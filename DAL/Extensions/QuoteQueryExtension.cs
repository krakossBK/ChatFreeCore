using ChatFreeCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class QuoteQueryExtension
{
    public static Quote? GetQuote(this IAppDbContext context, int id) => context.Query<Quote>()
        .FirstOrDefault(q => q.Id == id);

    public static List<Quote> GetQuotes(this IAppDbContext context, int? tickerId = null, DateTime? fromDate = null) => context.Query<Quote>()
        .Where(q => tickerId == null || q.TickerId == tickerId)
        .Where(q => fromDate == null || q.CbrDate == fromDate)
        .ToList();

    public static int AddQuote(this IAppDbContext context, Quote quote) => context.Store(quote).Id;

    public static bool DeleteQuote(this IAppDbContext context, int id) => context.Query<Quote>()
        .Where(w => w.Id == id)
        .ExecuteDelete() > 0;
}