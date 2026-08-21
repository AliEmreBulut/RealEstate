using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using RealEstate_Dapper_Api.Tests.Infrastructure;

namespace RealEstate_Dapper_Api.Tests.Ui;

public sealed class RoleSmokeTests : ReducedMotionPageTest
{
    [UiFact]
    public async Task PublicPages_OpenWithoutHttpOrConsoleErrors()
    {
        await AssertPagesAsync("/Default/Index", "/Listing/Index", "/AboutUs/Index", "/Login/Index", "/Register/Index");
    }

    [AdminUiFact]
    public async Task AdminCriticalPages_OpenWithoutHttpOrConsoleErrors()
    {
        await LoginAsync("REAL_ESTATE_ADMIN_USERNAME", "REAL_ESTATE_ADMIN_PASSWORD");
        await AssertPagesAsync("/Statistics/Index", "/BottomGrid/Index", "/AdminPropertyRequest/Index", "/Employee/Index", "/Product/Index");
    }

    [AgentUiFact]
    public async Task AgentCriticalPages_OpenWithoutHttpOrConsoleErrors()
    {
        await LoginAsync("REAL_ESTATE_AGENT_USERNAME", "REAL_ESTATE_AGENT_PASSWORD");
        await AssertPagesAsync("/EstateAgent/Dashboard/Index", "/EstateAgent/AssignedRequests/Index", "/EstateAgent/MyAdverts/Index");
    }

    [MemberUiFact]
    public async Task MemberCriticalPages_OpenWithoutHttpOrConsoleErrors()
    {
        await LoginAsync("REAL_ESTATE_MEMBER_USERNAME", "REAL_ESTATE_MEMBER_PASSWORD");
        await AssertPagesAsync("/Profile/Index", "/Favorite/Index", "/Property/CreatePropertyRequest");
    }

    private async Task LoginAsync(string usernameVariable, string passwordVariable)
    {
        await Page.GotoAsync(Url("/Login/Index"));
        await Page.Locator("#Username").FillAsync(Environment.GetEnvironmentVariable(usernameVariable)!);
        await Page.Locator("#Password").FillAsync(Environment.GetEnvironmentVariable(passwordVariable)!);
        await Page.Locator("button[type=submit]").ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Expect(Page).Not.ToHaveURLAsync(new Regex("/Login/Index", RegexOptions.IgnoreCase));
    }

    private async Task AssertPagesAsync(params string[] paths)
    {
        var consoleErrors = new List<string>();
        var failedResources = new List<string>();
        Page.Console += (_, message) =>
        {
            if (message.Type == "error") consoleErrors.Add(message.Text);
        };
        Page.Response += (_, response) =>
        {
            if (response.Status >= 400)
                failedResources.Add($"HTTP {response.Status}: {response.Url}");
        };

        foreach (var path in paths)
        {
            var response = await Page.GotoAsync(Url(path), new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            Assert.NotNull(response);
            Assert.True(
                response.Status is >= 200 and <= 399,
                $"{path} beklenmeyen HTTP {response.Status} yanıtını verdi.");
        }

        Assert.True(
            failedResources.Count == 0 && consoleErrors.Count == 0,
            $"Başarısız kaynaklar: {string.Join(Environment.NewLine, failedResources)}{Environment.NewLine}" +
            $"Tarayıcı konsol hataları: {string.Join(Environment.NewLine, consoleErrors)}");
    }

    private static string Url(string path) =>
        $"{Environment.GetEnvironmentVariable("REAL_ESTATE_UI_BASE_URL")!.TrimEnd('/')}{path}";
}
