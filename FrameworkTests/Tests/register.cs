using FrameworkTests.Base;
using FrameworkTests.Pages;
using FrameworkTests.Utils;
using Microsoft.Playwright;

namespace FrameworkTests.Tests
{
    public class Register : BaseTest
    {
        [Test]
        [Category("CreateAccount")]
        public async  Task SignUp()
        {
           var registerpage = new RegisterPage(page);

            await registerpage .navigate();
            await registerpage.SignUp();
            await registerpage.EnteFirstName("Alex");
            await registerpage.EnterLastName("Chal");
            await registerpage.EnterEmail("alexandros@gm.com");
            await registerpage.EnterPassword("1234512345");
            await registerpage.ClickSubmit("#submit");
            await registerpage.AssertUserCreated();
            
            await Screenshot.TakeScreenshot(page, TestContext.CurrentContext.Test.Name);
        }


        

    }

}