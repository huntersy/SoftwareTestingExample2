using Microsoft.Playwright;
using SoftwareTestingExample.Utilities;

namespace SoftwareTestingExample.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    protected async Task GoAsync(string path)
    {
        var response = await Page.GotoAsync(
            TestConfig.BaseUrl + path,
            new()
            {
                WaitUntil = WaitUntilState.Commit
            });

        if (response is null || response.Status >= 400)
        {
            throw new InvalidOperationException(
                $"Navigation to {path} failed: HTTP {response?.Status}");
        }
    }

    protected static Task VisibleAsync(ILocator locator)
    {
        return locator.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible
        });
    }
}
