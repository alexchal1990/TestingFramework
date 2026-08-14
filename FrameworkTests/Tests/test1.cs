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
        public async Task Visitpage()
        {
            var loginpage = new LoginPage(page);

            var homepage = await loginpage.Loginflow("alexandros@gm.com", "1234512345");
           
            var contact =   await homepage.ClickAddNewContact();
            
            await contact.Addcontactflow("Alex","Chal","25-1-1990","mike@gmail.com","07731465643","","","UK","west midland","bm13hg","England");
            
            

            
        }    
    }
}