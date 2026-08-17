
using System.Reflection;
using FrameworkTests.Config;
using Microsoft.Playwright;

namespace FrameworkTests.Utils
{
    public static class Screenshot
    {


        public static async Task TakeScreenshot(IPage page, string testname)
        {

            var projectRoot = AppContext.BaseDirectory.Split("\\bin\\")[0];
            Console.WriteLine($"Project Root: {projectRoot}");

            var folder = Path.Combine(projectRoot, "Screenshots");
            //Directory.CreateDirectory(folder);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var filepath = Path.Combine(folder, $"{testname}.png");

            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = filepath,
                FullPage = true
            });

        }



    }
}
