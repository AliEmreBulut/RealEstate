using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Ui;

public sealed class MemberFavoriteFlowTests : ReducedMotionPageTest
{
    [MemberMutationUiFact]
    public async Task Member_CanAddPersistAndRemoveFavorite()
    {
        await using var connection = new SqlConnection(ConnectionString());
        await connection.OpenAsync();
        var seed = await connection.QuerySingleAsync<FavoriteSeed>(
            """
            SELECT u.UserId, p.ProductID
            FROM AppUser u
            CROSS JOIN Product p
            WHERE u.Username=@username AND p.PortfolioNo=N'TEST-0001';
            """,
            new { username = Username() });

        await DeleteFavoriteAsync(connection, seed);
        try
        {
            var productTitle = await connection.ExecuteScalarAsync<string>(
                "SELECT Title FROM Product WHERE PortfolioNo=N'TEST-0001'");
            Assert.False(string.IsNullOrWhiteSpace(productTitle), "TEST-0001 seed ilani bulunamadi.");

            await LoginAsync();
            await Page.GotoAsync(Url("/Listing/Index"), new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

            var card = Page.Locator(".property-card").Filter(new LocatorFilterOptions { HasText = productTitle! });
            await card.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 15_000 });

            var button = card.Locator($"[data-favorite-product-id='{seed.ProductID}']").First;
            await Expect(button).ToBeVisibleAsync();
            await Expect(button).ToHaveAttributeAsync("aria-pressed", "false");

            await button.ClickAsync(new LocatorClickOptions { Force = true });
            await Expect(button).ToHaveAttributeAsync("aria-pressed", "true");
            Assert.Equal(1, await FavoriteCountAsync(connection, seed));

            await Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });
            button = Page.Locator($"[data-favorite-product-id='{seed.ProductID}']").First;
            await Expect(button).ToHaveAttributeAsync("aria-pressed", "true");

            await button.ClickAsync(new LocatorClickOptions { Force = true });
            await Expect(button).ToHaveAttributeAsync("aria-pressed", "false");
            Assert.Equal(0, await FavoriteCountAsync(connection, seed));
        }
        finally
        {
            await DeleteFavoriteAsync(connection, seed);
        }
    }

    private async Task LoginAsync()
    {
        await Page.GotoAsync(Url("/Login/Index"));
        await Page.Locator("#Username").FillAsync(Username());
        await Page.Locator("#Password").FillAsync(
            Environment.GetEnvironmentVariable("REAL_ESTATE_MEMBER_PASSWORD")!);
        await Page.Locator("button[type=submit]").ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Expect(Page).Not.ToHaveURLAsync(new Regex("/Login/Index", RegexOptions.IgnoreCase));
    }

    private static Task<int> FavoriteCountAsync(SqlConnection connection, FavoriteSeed seed) =>
        connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Favorites WHERE AppUserId=@UserId AND ProductId=@ProductID",
            seed);

    private static Task DeleteFavoriteAsync(SqlConnection connection, FavoriteSeed seed) =>
        connection.ExecuteAsync(
            "DELETE FROM Favorites WHERE AppUserId=@UserId AND ProductId=@ProductID",
            seed);

    private static string Url(string path) =>
        $"{Environment.GetEnvironmentVariable("REAL_ESTATE_UI_BASE_URL")!.TrimEnd('/')}{path}";

    private static string Username() =>
        Environment.GetEnvironmentVariable("REAL_ESTATE_MEMBER_USERNAME")!;

    private static string ConnectionString() =>
        Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING")!;

    private sealed class FavoriteSeed
    {
        public int UserId { get; init; }
        public int ProductID { get; init; }
    }
}
