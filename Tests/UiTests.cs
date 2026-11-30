using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using SoftwareTestingExample.Utilities;

namespace SoftwareTestingExample.Tests;

public class UiTest : PageTest
{
    private bool _tracingStarted;

    [SetUp]
    public async Task StartTracingAsync()
    {
        Page.SetDefaultTimeout(TestConfig.DefaultTimeoutMilliseconds);
        Page.SetDefaultNavigationTimeout(TestConfig.DefaultTimeoutMilliseconds);

        TestLogger.Log("test.started");

        await Context.Tracing.StartAsync(new()
        {
            Title = $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}",
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        _tracingStarted = true;
    }

    [TearDown]
    public async Task CaptureDiagnosticsAsync()
    {
        var failed =
            TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;

        var directory = Path.Combine(
            TestContext.CurrentContext.WorkDirectory,
            "TestResults",
            "FailureArtifacts"
        );

        var name =
            $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}";

        TestLogger.Log(
            failed ? "test.failed" : "test.passed",
            failed ? "Error" : "Information",
            new { TestContext.CurrentContext.Result.Message }
        );

        if (failed)
        {
            try
            {
                Directory.CreateDirectory(directory);

                await Page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(directory, $"{name}.png"),
                    FullPage = true
                });
            }
            catch (Exception exception)
            {
                TestLogger.Log(
                    "failure.screenshot.incomplete",
                    "Warning",
                    exception: exception
                );
            }
        }

        if (!_tracingStarted)
        {
            return;
        }

        try
        {
            if (failed)
            {
                Directory.CreateDirectory(directory);

                await Context.Tracing.StopAsync(new()
                {
                    Path = Path.Combine(directory, $"{name}.zip")
                });
            }
            else
            {
                await Context.Tracing.StopAsync();
            }

            _tracingStarted = false;
        }
        catch (Exception exception)
        {
            TestLogger.Log(
                "failure.trace.incomplete",
                "Warning",
                exception: exception
            );
        }
    }
}
