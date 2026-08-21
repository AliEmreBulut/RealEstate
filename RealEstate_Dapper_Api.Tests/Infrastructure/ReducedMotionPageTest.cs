using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace RealEstate_Dapper_Api.Tests.Infrastructure;

/// <summary>
/// Smooth scrolling and entrance animations keep elements moving, so Playwright's
/// actionability checks never observe a stable bounding box on CI.
/// </summary>
public abstract class ReducedMotionPageTest : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        ReducedMotion = ReducedMotion.Reduce
    };
}
