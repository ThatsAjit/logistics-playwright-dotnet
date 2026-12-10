using BlazeDemoTests.Support;
using Microsoft.Playwright;

namespace BlazeDemoTests.Pages;

/// <summary>BlazeDemo home page: departure/destination dropdowns and Find Flights.</summary>
public class HomePage : BasePage
{
    public HomePage(IPage page) : base(page)
    {
    }

    private ILocator From => Page.Locator("select[name='fromPort']");
    private ILocator To => Page.Locator("select[name='toPort']");
    private ILocator FindFlightsButton => Page.Locator("input[type='submit'][value='Find Flights']");

    public async Task<HomePage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/");
        await From.WaitForAsync();
        return this;
    }

    public Task<IReadOnlyList<string>> DepartureCitiesAsync() => OptionsAsync(From);

    public Task<IReadOnlyList<string>> DestinationCitiesAsync() => OptionsAsync(To);

    private static async Task<IReadOnlyList<string>> OptionsAsync(ILocator select) =>
        (await select.Locator("option").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    /// <summary>The "destination of the week" link under the search form opens the vacation page; returns its title.</summary>
    public async Task<string> OpenDestinationOfTheWeekAsync()
    {
        await Page.Locator("a[href='vacation.html']").ClickAsync();
        await Page.WaitForURLAsync(url => url.Contains("vacation"));
        return (await Page.TitleAsync()).Trim();
    }

    public async Task<FlightsPage> FindFlightsAsync(string from, string to)
    {
        await From.SelectOptionAsync(new SelectOptionValue { Label = from });
        await To.SelectOptionAsync(new SelectOptionValue { Label = to });
        await FindFlightsButton.ClickAsync();
        return await new FlightsPage(Page).WaitForLoadAsync();
    }
}
