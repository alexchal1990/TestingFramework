using Microsoft.Playwright;
using System.Threading.Tasks;

namespace FrameworkTests.Utils
{
    public  class ElementHelpers
    
    //instead of writting 
    // await page.clickasync('#login);
    //we write
    // await ElementHelpers.Click(_page,'#login');
        
    {

        private readonly IPage _page;
        
        public ElementHelpers(IPage page)
        {
            _page = page;
        }

        public  async Task Click(IPage page,string selector)
        {
            await WaitHelpers.SafeClick(page,selector);
        }
        public  async Task Type(IPage page,string selector,string text)
        {
            await WaitHelpers.Safetype(page,selector, text);
        }
    }
}