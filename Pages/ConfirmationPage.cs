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

    public async Task<ConfirmationPage> WaitForLoadAsync()
    {
        await Title.WaitForAsync();
        await Rows.First.WaitForAsync();
        return this;
    }

    public async Task<string> TitleAsync() => (await Title.InnerTextAsync()).Trim();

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
