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

    /// <summary>The column headers of the results table; Departs and Arrives carry the searched cities.</summary>
    public async Task<IReadOnlyList<string>> ColumnHeadersAsync() =>
        (await Page.Locator("table th").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    /// <summary>The Airline column, one entry per flight.</summary>
    public async Task<IReadOnlyList<string>> AirlinesAsync() => (await FlightsAsync()).Select(f => f[1]).ToList();

    /// <summary>The Price column without its currency sign, e.g. "472.56", one entry per flight.</summary>
    public async Task<IReadOnlyList<string>> FaresAsync()
    {
        var fares = new List<string>();
        foreach (var row in await Rows.AllAsync())
        {
            fares.Add((await row.Locator("td").Last.InnerTextAsync()).Trim().TrimStart('$'));
        }
        return fares;
    }

    /// <summary>1-based index of the flight with the lowest fare.</summary>
    public async Task<int> CheapestFlightIndexAsync()
    {
        var fares = (await FaresAsync()).Select(f => decimal.Parse(f, System.Globalization.CultureInfo.InvariantCulture)).ToList();
        return fares.IndexOf(fares.Min()) + 1;
    }

    /// <summary>The "Travel The World" brand link in the navbar returns to the search page.</summary>
    public async Task<HomePage> GoHomeAsync()
    {
        await Page.Locator("a.brand[href='index.php']").ClickAsync();
        await Page.Locator("select[name='fromPort']").WaitForAsync();
        return new HomePage(Page);
    }

    /// <summary>1-based row index.</summary>
    public async Task<PurchasePage> ChooseFlightAsync(int index)
    {
        await Rows.Nth(index - 1).Locator("input[type='submit']").ClickAsync();
        return await new PurchasePage(Page).WaitForLoadAsync();
    }
}
