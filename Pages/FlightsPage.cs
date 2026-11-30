using Microsoft.Playwright;

namespace BlazeDemoTests.Pages;

/// <summary>Flight results (reserve.php): one row per flight with a Choose This Flight button.</summary>
public class FlightsPage : BasePage
{
    public FlightsPage(IPage page) : base(page)
    {
    }

    private ILocator Heading => Page.Locator("h3");
    public ILocator Rows => Page.Locator("table tbody tr");

    public async Task<FlightsPage> WaitForLoadAsync()
    {
        await Heading.WaitForAsync();
        await Rows.First.WaitForAsync();
        return this;
    }

    public async Task<string> HeadingAsync() => (await Heading.InnerTextAsync()).Trim();

    public Task<int> FlightCountAsync() => Rows.CountAsync();

    /// <summary>Each flight as [flight number, airline, departs, arrives, price]; the Choose column is skipped.</summary>
    public async Task<IReadOnlyList<IReadOnlyList<string>>> FlightsAsync()
    {
        var result = new List<IReadOnlyList<string>>();
        foreach (var row in await Rows.AllAsync())
        {
            result.Add((await row.Locator("td").AllInnerTextsAsync()).Skip(1).Select(t => t.Trim()).ToList());
        }
        return result;
    }

    /// <summary>1-based row index.</summary>
    public async Task<PurchasePage> ChooseFlightAsync(int index)
    {
        await Rows.Nth(index - 1).Locator("input[type='submit']").ClickAsync();
        return await new PurchasePage(Page).WaitForLoadAsync();
    }
}
