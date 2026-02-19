using ChatFreeCore.Models.Entities;

namespace ChatFreeCore.DAL.Extensions
{
    public static class ChangeHistoryQueryExtensions
    {

        /// <summary>
        /// Добавить запись ChangeHistory
        /// </summary>
        /// <param name="changeHistory">changeHistory</param>
        /// <returns>true OR false</returns>
        public static bool AddChangeHistory(this IAppDbContext context, ChangeHistory changeHistory)
        {
            context.Store(new ChangeHistory
            {
                AdId = changeHistory.AdId,
                Action = changeHistory.Action,
                AdStatusId = changeHistory.AdStatusId,
                ChangeDate = changeHistory.ChangeDate,
                Text = changeHistory.Text
            });

            return true;
        }

        /// <summary>
        /// Признак того, что есть запись по ChangeHistory.
        /// </summary>
        /// <param name="context">IAppDbContext</param>
        /// <param name="adId">adId</param>
        /// <returns>true OR false</returns>
        public static bool IsChangeHistory(this IAppDbContext context, int adId)
        {
            ChangeHistory? isChangeHistory = context.Query<ChangeHistory>()
                .Where(w => w.AdId == adId)
                .FirstOrDefault();
            return isChangeHistory != null;
        }


        /// <summary>
        /// получения всех данных по Объявлению
        /// ChangeHistory
        /// </summary>
        public static List<ChangeHistory> GetChangeHistory(this IAppDbContext context, int adId)
        {
            return [.. context.Query<ChangeHistory>()
                              .Where(w => w.AdId == adId)
                              .OrderByDescending(w => w.ChangeDate)];
        }

        /// <summary>
        /// получения ID последней записи по Объявлению из Истории Изменений 
        /// ChangeHistory
        /// </summary>
        public static int GetLastIdChangeHistory(this IAppDbContext context, int adId)
        {
            if (IsChangeHistory(context, adId))
                return context.Query<ChangeHistory>()
                                  .Where(w => w.AdId == adId)
                                  .OrderByDescending(c => c.Id)
                                  .Select(c => c.Id)
                                  .FirstOrDefault();
            else
                return 0;
        }
    }
}
