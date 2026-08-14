
using FrameworkTests.Utils;
using Microsoft.Playwright;

namespace FrameworkTests.Pages
{
    public class RegisterPage
    {
        private readonly IPage _page;
        private readonly ElementHelpers _helpers;

        //LOCATORS
        private  string Signup = "#signup";


        private string firstName => "#firstName";
        private  string lastName => "#lastName";
        private  string email => "#email";

        private  string password => "#password";

        private  string submit => "#submit";


        

        public RegisterPage(IPage page)
        {
            _page = page;
            _helpers = new ElementHelpers(page);
        }

         public async Task navigate()
            {
                var homepage = new LoginPage(_page);
                 await homepage.visitpage();
            }
        

            public async Task SignUp()
            {
                await _helpers.Click(_page,Signup);
            }

            public async Task EnteFirstName(string firstname)
            {
            await _helpers.Type(_page,firstName,firstname);
            }

            public async Task EnterLastName(string lastname)
            {
            await _helpers.Type(_page,lastName,lastname);
            }

            public async Task EnterEmail(string Email)
            {
            await _helpers.Type(_page,email,Email);
            }

            public async Task EnterPassword(string Password)
            {
            await _helpers.Type(_page,password,Password);
            }

            public async Task ClickSubmit(string submit)
            {
            await _helpers.Click(_page,submit);
            }
            
            public async Task AssertUserCreated()
            {
                var title = await _page.TitleAsync();
             Assert.IsTrue(title.Contains("Address"),
             $"!!ASSERT FAILED!! on AssertUserIsCreated. \n"+
             $"Reason: Page title does not contain 'Address' .\n"+
             $"Actual Title: '{title}'"
             );

            }   
        }

    }

    
