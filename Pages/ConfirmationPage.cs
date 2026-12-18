using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace BlazeDemoTests.Pages;

/// <summary>Confirmation page (confirmation.php): a title and a two-column table of booking details.</summary>
public class ConfirmationPage : BasePage
{
    public ConfirmationPage(IPage page) : base(page)
    {
    }

    private ILocator Title => Page.Locator("h1");
    private ILocator Rows => Page.Locator("table tr");
    private ILocator Json => Page.Locator("pre");

    public async Task<ConfirmationPage> WaitForLoadAsync()
    {
        await Title.WaitForAsync();
        await Rows.First.WaitForAsync();
        return this;
    }

    public async Task<string> TitleAsync() => (await Title.InnerTextAsync()).Trim();

    /// <summary>The raw JSON block printed under the table: the payment authorisation the demo pretends to have made.</summary>
    public async Task<string> JsonAsync() => (await Json.InnerTextAsync()).Trim();

    /// <summary>A string value from the JSON block by its key, e.g. "id", "status" or the nested "cardNumber".</summary>
    public async Task<string> JsonValueAsync(string key)
    {
        var json = await JsonAsync();
        var m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"([^\"]*)\"");
        if (!m.Success)
        {
            throw new InvalidOperationException($"No \"{key}\" in confirmation JSON: {json}");
        }
        return m.Groups[1].Value;
    }

    /// <summary>Every href inside the JSON block's _links section.</summary>
    public async Task<IReadOnlyList<string>> JsonLinksAsync() =>
        Regex.Matches(await JsonAsync(), "\"href\"\\s*:\\s*\"([^\"]*)\"").Select(m => m.Groups[1].Value).ToList();

    /// <summary>The "Travel The World" brand link in the navbar returns to the search page.</summary>
    public async Task<HomePage> GoHomeAsync()
    {
        await Page.Locator("a.brand[href='index.php']").ClickAsync();
        await Page.Locator("select[name='fromPort']").WaitForAsync();
        return new HomePage(Page);
    }

    /// <summary>"Id" -> "1796035667415", "Status" -> "PendingCapture", "Amount" -> "555 USD", ...</summary>
    public async Task<IReadOnlyDictionary<string, string>> DetailsAsync()
    {
        var map = new Dictionary<string, string>();
        foreach (var row in await Rows.AllAsync())
        {
            var cells = await row.Locator("td").AllInnerTextsAsync();
            if (cells.Count >= 2)
            {
                map[cells[0].Trim()] = cells[1].Trim();
            }
        }
        return map;
    }
}
