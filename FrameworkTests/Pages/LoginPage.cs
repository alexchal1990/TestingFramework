using FrameworkTests.Utils;
using Microsoft.Playwright;
using Microsoft.VisualBasic;

namespace FrameworkTests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        private readonly ElementHelpers _helpers;

        public LoginPage(IPage page)
        {
            _page = page;
            _helpers = new ElementHelpers(page);  
                   
        }
        //LOCATORS
        private  string email => "#email";

        private  string password => "#password";

        private  string submit => "#submit";

        private string logout => "#logout";
        public async Task visitpage()
        {
         await _page.GotoAsync("https://thinking-tester-contact-list.herokuapp.com");
         var loginPage = new LoginPage(_page);
         Assert.IsTrue((await _page.TitleAsync()).Contains("Contact")); 
        }

        public async Task Email(String Email)
        {
            await _helpers.Type(_page,email,Email);
        }

        public async Task Password(String Password)
        {
            await _helpers.Type(_page,password,Password);
        }

        public async Task ClickSubmit()
        {
            
            await _helpers.Click(_page,submit);
        }

         public async Task AssertUserLoggedIn()
            {
                await WaitHelpers.WaitForVisible(_page,logout);
             Assert.IsTrue((await _page.TitleAsync()).Contains("Contact"));
            }


        public async Task<contactListPage> Loginflow(string email,string password)
        {
            await visitpage();
            await  Email(email);
            await Password(password);
            await ClickSubmit();
            await AssertUserLoggedIn();

            return new contactListPage(_page);

            
        }
    
          
       

        

        
    }
}