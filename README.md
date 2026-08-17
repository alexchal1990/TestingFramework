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

public class ExamplePage : BasePage
{
    public ExamplePage(IPage page) : base(page) {}

    public async Task GoToExampleSite()
    {
        await Page.GotoAsync("https://example.com");
    }

    public async Task ClickElement(string selector)
    {
        await Page.ClickAsync(selector);
    }

    public async Task FillField(string selector, string text)
    {
        await Page.FillAsync(selector, text);
    }
}


---

🧪 Example Test (ExampleTest.cs)

[Test]
public async Task Example_Page_Works()
{
    var examplePage = new ExamplePage(Page);

    await examplePage.GoToExampleSite();
    await examplePage.ClickElement("text=More information");
    await examplePage.FillField("#search", "playwright");

    Assert.IsTrue(Page.Url.Contains("example"));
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
