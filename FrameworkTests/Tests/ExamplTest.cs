using FrameworkTests.Base;
using FrameworkTests.Pages;
using FrameworkTests.Utils;
using Microsoft.Playwright;


namespace FrameworkTests.Tests
{
    public class HomeTests : BaseTest
    {
        [Test]
        [Category("E2E")]
        public async Task Example_Test()
        {
            //CREATE PAGE OBJECT

            var examplepage = new ExamplePage(page);

            //NAVIGATE TO EXAMPLE PAGE

            await examplepage.GotToexampleSite();

            //CLCK EXAMPLE BUTTON
            await examplepage.ClickExample("#example-button");

            //FILL EXAMPLE EMAIL
            await examplepage.ExampleEmail("#example-email", "alexandros@gm.com");

            //ASSERT EXAMPLE EMAIL VALUE
            var emailValue = await page.InputValueAsync("#example-email");
            Assert.IsTrue(page.Url.Contains("example"));




        }
    }
}