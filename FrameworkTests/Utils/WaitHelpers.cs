using Microsoft.Playwright;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace FrameworkTests.Utils
{   
    public class WaitHelpers{
    private readonly IPage _page;
    public  WaitHelpers(IPage page)
    {
        _page = page;
    }   
    

    
    public  static async Task WaitForVisible(IPage page, string selector , int timeout = 5000)
    {
        try
         {

        await page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions
        {   State = WaitForSelectorState.Visible,
            Timeout = timeout
        });
         }
         catch (Exception ex)
            {
                throw new Exception(
                    $"WaitForVisible failed. Selector: {selector}. Timeout: {timeout}ms. Eroor: {ex.Message}",
                    ex
                );
            }
    }
    public static async Task SafeClick(IPage page, string selector, int timeout = 5000)
    {
        try
        {   
            Console.WriteLine($"[Click]: Selector : {selector}");
            await WaitForVisible(page,selector,timeout);
            await page.ClickAsync(selector);
        
        }
             catch (Exception ex)
            {
                throw new Exception(
                    $"Safeclick FAILED. Selector: {selector}. Timeout: {timeout}ms. Reason: {ex.Message}",
                    ex
                );
            }
        
        }
    public static async Task Safetype (IPage page , string selector,string text,int timeout = 5000)
        {
            try{
            Console.WriteLine($"[Type] : '{text}' into selector : {selector}");
            await WaitForVisible(page ,selector, timeout);
            await page.FillAsync(selector, text);
            }
             catch (Exception ex)
            {
                throw new Exception(
                    $"Safetype FAILED: Selector: {selector}. text: '{text}' Timeout: {timeout}ms. Reason: {ex.Message}",
                    ex
                );
            }
        }
    }
}
