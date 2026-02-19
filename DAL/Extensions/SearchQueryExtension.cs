using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL.Extensions;

public static class SearchQueryExtension
{
    public static List<int> GetOffersTextSearch(this IAppDbContext context, int senderId, string textSearch, bool? isBuy = null)
    {
        var sql = @"SELECT Offers.Id As OfferId, 
AdProducts.Name As AdProdName, 
ProductCategories.Name AsProsCatName,
Users.CompanyName As UserCompName
FROM Users FULL OUTER JOIN 
Ads ON Users.Id = Ads.SenderId FULL OUTER JOIN 
AdProducts FULL OUTER JOIN 
ProductCategories ON AdProducts.ProductCategoryId = ProductCategories.Id ON Ads.Id = AdProducts.AdId FULL OUTER JOIN 
Offers ON Ads.Id = Offers.AdId 
WHERE Offers.SenderId = @SenderId AND (AdProducts.Name LIKE '%' + @TextSearch + '%' OR ProductCategories.Name  LIKE '%' + @TextSearch + '%' OR Users.CompanyName  LIKE '%' + @TextSearch + '%')";

        if (isBuy.HasValue)
            sql += " AND Ads.IsBuy = " + (isBuy.Value ? "1" : "0");

        return context.Database
            .SqlQueryRaw<int>(sql,
                new SqlParameter("SenderId", senderId),
                new SqlParameter("TextSearch", textSearch)
            )
            .ToList();
    }

    public static List<int> GetFavoritesTextSearch(this IAppDbContext context, int senderId, string textSearch, bool? isBuy = null)
    {
        var sql = @"SELECT UsersFavoriteAds.AdId As UsersFavoriteAdId, 
AdProducts.Name As AdProdName, 
ProductCategories.Name AsProsCatName,
Users.CompanyName As UserCompName
FROM dbo.Users FULL OUTER JOIN 
dbo.Ads ON dbo.Users.Id = dbo.Ads.SenderId FULL OUTER JOIN 
dbo.AdProducts FULL OUTER JOIN 
dbo.ProductCategories ON dbo.AdProducts.ProductCategoryId = dbo.ProductCategories.Id ON dbo.Ads.Id = dbo.AdProducts.AdId FULL OUTER JOIN 
dbo.UsersFavoriteAds ON dbo.Ads.Id = dbo.UsersFavoriteAds.AdId 
WHERE dbo.UsersFavoriteAds.UserId = @SenderId AND (dbo.AdProducts.Name LIKE '%' + @TextSearch + '%' OR dbo.ProductCategories.Name  LIKE '%' + @TextSearch + '%' OR dbo.Users.CompanyName  LIKE '%' + @TextSearch + '%')";

        if (isBuy.HasValue)
            sql += " AND Ads.IsBuy = " + (isBuy.Value ? "1" : "0");

        return context.Database
            .SqlQueryRaw<int>(sql,
                new SqlParameter("SenderId", senderId),
                new SqlParameter("TextSearch", textSearch)
            )
            .ToList();
    }
}