using NUnit.Framework;
using Microsoft.Playwright;
using FrameworkTests.Config;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using FrameworkTests.Utils;

namespace FrameworkTests.Base
{
    public class BaseTest
    {
        protected IPlaywright playwright;
        protected IBrowser Browser;
        protected IBrowserContext Context;
        protected IPage page;

        [SetUp]
        public async Task SetUp()
        {
            //Start playwright
            playwright = await Microsoft.Playwright.Playwright.CreateAsync();

            //Read values from settings.json

            var browsername = ConfigReader.Get("browser");
            var headless = bool.Parse(ConfigReader.Get("headless"));
            var baseUrl = ConfigReader.Get("baseUrl");


            //Launch correct browser

            Browser = browsername switch
            {
                BrowserTypes.Firefox => await playwright.Firefox.LaunchAsync(new() { Headless = headless }),
                BrowserTypes.Chromium => await playwright.Chromium.LaunchAsync(new() { Headless = headless }),
                BrowserTypes.Webkit => await playwright.Webkit.LaunchAsync(new() { Headless = headless })

            };

            //create context+page
            bool enableTrace = bool.Parse(ConfigReader.Get("enableTrace"));
            Context = await Browser.NewContextAsync();

            //Start Tracing if enabled
            if (enableTrace)
            {
                await Context.Tracing.StartAsync(new TracingStartOptions
                {
                    Screenshots = true,
                    Snapshots = true,
                    Sources = true
                });
                page = await Context.NewPageAsync();

                //navigate to base url 
                await page.GotoAsync(baseUrl);
            }
        }


        [TearDown]
        public async Task TearDown()
        {
            Console.WriteLine("///////////////////////////////////teardown started///////////////////////////////////////");

            bool enableReporting = bool.Parse(ConfigReader.Get("enableReporting"));
            bool enableTrace = bool.Parse(ConfigReader.Get("enabletrace"));
            bool enableScreenshots = bool.Parse(ConfigReader.Get("enableScreenshots"));

            //Only Report On Failure

            if (enableTrace)
            {
                var tracePath = $"{ConfigReader.Get("tracePath")}/{TestContext.CurrentContext.Test.Name}.zip";
                await Context.Tracing.StopAsync(new() { Path = tracePath });
                TestContext.AddTestAttachment(tracePath, " Playwright Trace");
            }
            if (enableScreenshots)
            {
                Console.WriteLine("SCREENSHOT STARTED");


                await Screenshot.TakeScreenshot(page, TestContext.CurrentContext.Test.Name);

                Console.WriteLine("SCREENSHOT TAKEN");
            }

            await Context.CloseAsync();
            await Browser.CloseAsync();
            playwright.Dispose();

            Console.WriteLine("///////////////////////////////////teardown ended///////////////////////////////////////");
        }
    }
}

