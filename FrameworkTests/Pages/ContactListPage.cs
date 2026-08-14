using FrameworkTests.Utils;
using Microsoft.Playwright;


namespace FrameworkTests.Pages
{
    public class contactListPage
    {
        private readonly IPage _page;

        private readonly ElementHelpers _helpers;

        public contactListPage(IPage page)
        {
            _page = page;
            _helpers = new ElementHelpers(page);
        }

        //LOCATORS 

        private string addcomtactbtn => "#add-contact";

        public async Task<AddContactPage> ClickAddNewContact()
        {
            await  WaitHelpers.SafeClick(_page,addcomtactbtn);
            return new AddContactPage(_page);
        }
        

    }
}