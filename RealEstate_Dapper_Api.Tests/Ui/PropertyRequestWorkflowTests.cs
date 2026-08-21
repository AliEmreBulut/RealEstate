using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Ui;

public sealed class PropertyRequestWorkflowTests : ReducedMotionPageTest
{
    [PropertyRequestWorkflowUiFact]
    public async Task MemberSubmit_AdminAssign_AgentProgress_WorksEndToEnd()
    {
        var marker = $"workflow-{Guid.NewGuid():N}";
        await using var connection = new SqlConnection(ConnectionString());
        await connection.OpenAsync();

        try
        {
            var categoryId = await connection.ExecuteScalarAsync<int>(
                "SELECT CategoryID FROM Category WHERE CategoryName=N'Test Konut'");
            Assert.True(categoryId > 0, "Test Konut kategorisi seed verisinde bulunamadi.");

            await LoginAsync("REAL_ESTATE_MEMBER_USERNAME", "REAL_ESTATE_MEMBER_PASSWORD");
            await Page.GotoAsync(Url("/Property/CreatePropertyRequest"),
                new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await Page.Locator("#NameSurname").FillAsync("Workflow Member");
            await Page.Locator("#Email").FillAsync("workflow@example.invalid");
            await Page.Locator("#PhoneNumber").FillAsync("5551112233");
            await Page.Locator("#CategoryID").SelectOptionAsync(categoryId.ToString());
            await Page.Locator("#City").FillAsync("Istanbul");
            await Page.Locator("#District").FillAsync("Kadikoy");
            await Page.Locator("#Price").FillAsync("1250000");
            await Page.Locator("#Title").FillAsync(marker);
            await Page.Locator("#Description").FillAsync($"{marker} integration test request");
            await Page.EvaluateAsync(
                "document.getElementById('property-request-form')?.requestSubmit()");
            await Page.WaitForURLAsync(
                new Regex("/Profile/Index", RegexOptions.IgnoreCase),
                new PageWaitForURLOptions { Timeout = 60_000 });

            var request = await RequestStateAsync(connection, marker);
            Assert.Equal("Pending", request.Status);
            Assert.NotEqual(Guid.Empty, request.SubmissionKey);
            Assert.Equal(1, await HistoryCountAsync(connection, request.PropertyRequestId));

            await LoginAsync("REAL_ESTATE_ADMIN_USERNAME", "REAL_ESTATE_ADMIN_PASSWORD");
            await Page.GotoAsync(Url("/AdminPropertyRequest/Index"),
                new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            var adminRow = Page.Locator("tbody tr").Filter(new LocatorFilterOptions { HasText = marker });
            await Expect(adminRow).ToBeVisibleAsync();
            var assignForm = adminRow.Locator("form:has(select[name='AgentId'])").First;
            await assignForm.Locator("select[name='AgentId']")
                .SelectOptionAsync(new SelectOptionValue { Label = "Test Agent" });
            await SubmitFormAsync(assignForm);

            request = await RequestStateAsync(connection, marker);
            Assert.Equal("Assigned", request.Status);
            Assert.NotNull(request.AssignedAgentId);
            Assert.NotNull(request.ConvertedProductId);
            Assert.Equal(2, await HistoryCountAsync(connection, request.PropertyRequestId));

            await LoginAsync("REAL_ESTATE_AGENT_USERNAME", "REAL_ESTATE_AGENT_PASSWORD");
            await Page.GotoAsync(Url("/EstateAgent/AssignedRequests/Index"),
                new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            var agentCard = Page.Locator(".card").Filter(new LocatorFilterOptions { HasText = marker });
            await Expect(agentCard).ToBeVisibleAsync();
            var progressForm = agentCard.Locator("form:has(select[name='Status'])").First;
            await progressForm.Locator("select[name='Status']")
                .SelectOptionAsync(new SelectOptionValue { Value = "Contacted" });
            await progressForm.Locator("input[name='CustomerMessage']")
                .FillAsync("Musteri ile gorusuldu.");
            await SubmitFormAsync(progressForm);

            request = await RequestStateAsync(connection, marker);
            Assert.Equal("Contacted", request.Status);
            Assert.Equal(3, await HistoryCountAsync(connection, request.PropertyRequestId));
        }
        finally
        {
            await CleanupAsync(connection, marker);
        }
    }

    /// <summary>
    /// Submits through the form itself because the panel tables keep reflowing on CI,
    /// so the submit buttons never satisfy Playwright's stability check.
    /// </summary>
    private async Task SubmitFormAsync(ILocator form)
    {
        await Page.RunAndWaitForResponseAsync(
            () => form.EvaluateAsync("element => element.requestSubmit()"),
            response => response.Request.IsNavigationRequest && response.Request.Method == "POST",
            new PageRunAndWaitForResponseOptions { Timeout = 60_000 });
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private async Task LoginAsync(string usernameVariable, string passwordVariable)
    {
        await Page.Context.ClearCookiesAsync();
        await Page.GotoAsync(Url("/Login/Index"), new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await Page.Locator("#Username").FillAsync(Environment.GetEnvironmentVariable(usernameVariable)!);
        await Page.Locator("#Password").FillAsync(Environment.GetEnvironmentVariable(passwordVariable)!);
        await Page.EvaluateAsync("document.querySelector('form.auth-form')?.requestSubmit()");
        await Page.WaitForURLAsync(
            url => !url.Contains("/Login/Index", StringComparison.OrdinalIgnoreCase),
            new PageWaitForURLOptions { Timeout = 60_000 });
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    private static Task<RequestState> RequestStateAsync(SqlConnection connection, string marker) =>
        connection.QuerySingleAsync<RequestState>(
            """
            SELECT PropertyRequestId, Status, SubmissionKey, AssignedAgentId, ConvertedProductId
            FROM PropertyRequest WHERE Title=@marker;
            """,
            new { marker });

    private static Task<int> HistoryCountAsync(SqlConnection connection, int propertyRequestId) =>
        connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM PropertyRequestStatusHistory WHERE PropertyRequestId=@propertyRequestId",
            new { propertyRequestId });

    private static Task CleanupAsync(SqlConnection connection, string marker) =>
        connection.ExecuteAsync(
            """
            DECLARE @requestId INT, @productId INT;
            SELECT @requestId=PropertyRequestId, @productId=ConvertedProductId
            FROM PropertyRequest WHERE Title=@marker;

            IF @requestId IS NOT NULL
            BEGIN
                UPDATE PropertyRequest SET ConvertedProductId=NULL WHERE PropertyRequestId=@requestId;
                DELETE FROM PropertyRequest WHERE PropertyRequestId=@requestId;
            END;

            IF @productId IS NOT NULL
            BEGIN
                DELETE FROM Favorites WHERE ProductId=@productId;
                DELETE FROM ProductImage WHERE ProductID=@productId;
                DELETE FROM ProductDetails WHERE ProductID=@productId;
                DELETE FROM ProductAssignmentHistory WHERE ProductId=@productId;
                DELETE FROM Product WHERE ProductID=@productId;
            END;
            """,
            new { marker });

    private static string Url(string path) =>
        $"{Environment.GetEnvironmentVariable("REAL_ESTATE_UI_BASE_URL")!.TrimEnd('/')}{path}";

    private static string ConnectionString() =>
        Environment.GetEnvironmentVariable("REAL_ESTATE_TEST_CONNECTION_STRING")!;

    private sealed class RequestState
    {
        public int PropertyRequestId { get; init; }
        public string Status { get; init; } = string.Empty;
        public Guid SubmissionKey { get; init; }
        public int? AssignedAgentId { get; init; }
        public int? ConvertedProductId { get; init; }
    }
}
