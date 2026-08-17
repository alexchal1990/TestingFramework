📘 Playwright C# Boilerplate Framework

A clean, minimal, and extensible automation framework built with Playwright for .NET.
Designed as a reusable template for any new UI automation project.

---

🚀 Features

• Clean base architecture (BaseTest, BasePage, FrameworkTestBase)
• Modular folder structure (Config, Core, Utils)
• Screenshot & Trace helpers (saved outside bin/)
• ConfigReader with absolute project root resolution
• Example Page + Example Test included
• No selectors, no project-specific logic
• Ready to extend for any application


---

📁 Folder Structure

FrameworkTests/
│-- settings.json
|
├── Base/
│   ├── BaseTest.cs
│   └── BasePage.cs
│
├── Config/
│   ├── ConfigReader.cs
│   
│
├── Core/
│   ├── PlaywrightDriver.cs
│   └── BrowserFactory.cs
│
├── Utils/
│   ├── Screenshot.cs
│   └── TraceHelper.cs
│
├── PageObjects/
│   └── ExamplePage.cs
│
└── Tests/
    └── ExampleTest.cs


---

⚙️ Installation

1️⃣ Install Playwright NuGet package

dotnet add package Microsoft.Playwright


2️⃣ Install Playwright browsers

pwsh
> playwright install


or

npx playwright install


---

🧩 Configuration

settings.json is intentionally minimal:

{
  "browser": "chromium",
  "headless": true,
  "slowMo": 0,
  "baseUrl": ""
}


---

🧪 Running Tests

dotnet test


---

📄 Example Page (ExamplePage.cs)

using FrameworkTests.Utils;
using Microsoft.Playwright;
using Microsoft.VisualBasic;

namespace FrameworkTests.Pages
{
    public class ExamplePage
    {
        private readonly IPage _page;

        private readonly ElementHelpers _helpers;

        public ExamplePage(IPage page)
        {
            _page = page;
            _helpers = new ElementHelpers(page);  
                   
        }
        //LOCATORS
       
        public async Task GotToexampleSite()
        {
         await _page.GotoAsync("example.com/login");
        
        }

        public async Task ExampleEmail(string selector, string Selector)
        {
            await _helpers.Type(_page, selector,Selector);
        }

        public async Task FillExampleEmail(string email, string selector)
        {
            await _helpers.Type(_page, selector, email);
        }

        public async Task ClickExample(string selector)
        {
            
            await _helpers.Click(_page,selector);
        }
    }
}

---

Example Test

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
            await examplepage.FillExampleEmail("alexandros@gm.com", "#example-email");

            //ASSERT EXAMPLE EMAIL VALUE
            var emailValue = await page.InputValueAsync("#example-email");
            Assert.IsTrue(page.Url.Contains("example"));

        }
    }
}

---
📸 Screenshots & Traces

All output files are saved outside the bin/Debug/net8.0 directory:

/Screenshots
/Traces


This keeps the project clean and avoids losing files on rebuild.

---

🧼 Boilerplate Philosophy

This framework is intentionally minimal:

• No selectors
• No URLs
• No business logic
• No project-specific helpers
• No PageObjects tied to an application


You extend it by adding your own PageObjects and Tests.

---

🤝 Contributing

Feel free to add:

• New PageObjects
• New Tests
• New Helpers
• Additional configuration options


The boilerplate remains clean and reusable.

---

📜 License

MIT — free to use in any project.

---
