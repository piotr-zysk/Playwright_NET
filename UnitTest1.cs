using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;
using System.Text.RegularExpressions;

namespace PlaywrightTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public partial class FirstTest : PageTest
{
    [Test]
    public async Task HomepageHasCorrectTitle()
    {
        await Page.GotoAsync("https://playwright.dev");

        // Assert title
        await Expect(Page).ToHaveTitleAsync(MyRegex());
    }

    [Test]
    public async Task GetStartedLinkNavigatesCorrectly()
    {
        await Page.GotoAsync("https://playwright.dev");

        // Click "Get started"
        await Page.GetByRole(AriaRole.Link, new() { Name = "Get started" }).ClickAsync();

        // Assert URL
        await Expect(Page).ToHaveURLAsync(MyRegex1());
    }
    
    [Test]
    public async Task StarLinkNavigatesCorrectlyToNewPage()
    {
        await Page.GotoAsync("https://playwright.dev");

        // Click star link and capture the new tab (popup)
        var popup = await Page.RunAndWaitForPopupAsync(async () =>
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "Star microsoft/playwright on GitHub" }).ClickAsync();
        });

        await popup.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        // Assert URL on the new tab
        await Expect(popup).ToHaveURLAsync("https://github.com/microsoft/playwright");
    }

    [GeneratedRegex("Playwright")]
    private static partial Regex MyRegex();
    
    [GeneratedRegex(".*intro")]
    private static partial Regex MyRegex1();
}
