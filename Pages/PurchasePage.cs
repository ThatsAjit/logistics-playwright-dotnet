using Microsoft.Playwright;

namespace BlazeDemoTests.Pages;

/// <summary>Purchase page (purchase.php): reservation summary plus the payment form.</summary>
public class PurchasePage : BasePage
{
    /// <summary>Feature-table keys to input ids.</summary>
    private static readonly Dictionary<string, string> FieldIds = new()
    {
        ["name"] = "inputName",
        ["address"] = "address",
        ["city"] = "city",
        ["state"] = "state",
        ["zip code"] = "zipCode",
        ["card number"] = "creditCardNumber",
        ["month"] = "creditCardMonth",
        ["year"] = "creditCardYear",
        ["name on card"] = "nameOnCard",
    };

    public PurchasePage(IPage page) : base(page)
    {
    }

    private ILocator Heading => Page.Locator("h2");
    private ILocator SummaryLines => Page.Locator(".container p");
    private ILocator CardType => Page.Locator("#cardType");
    private ILocator RememberMe => Page.Locator("#rememberMe");
    private ILocator PurchaseButton => Page.Locator("input[type='submit'][value='Purchase Flight']");

    public async Task<PurchasePage> WaitForLoadAsync()
    {
        await Heading.WaitForAsync();
        await PurchaseButton.WaitForAsync();
        return this;
    }

    public async Task<string> HeadingAsync() => (await Heading.InnerTextAsync()).Trim();

    /// <summary>"Airline" -> "United", "Flight Number" -> "UA954", "Price" -> "400", "Total Cost" -> "914.76", ...</summary>
    public async Task<IReadOnlyDictionary<string, string>> SummaryAsync()
    {
        var map = new Dictionary<string, string>();
        foreach (var line in await SummaryLines.AllInnerTextsAsync())
        {
            var colon = line.IndexOf(':');
            if (colon > 0)
            {
                map[line[..colon].Trim()] = line[(colon + 1)..].Trim();
            }
        }
        return map;
    }

    public async Task<IReadOnlyList<string>> CardTypesAsync() =>
        (await CardType.Locator("option").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task<PurchasePage> FillAsync(IReadOnlyDictionary<string, string> form)
    {
        foreach (var (key, value) in form)
        {
            if (key == "card type")
            {
                await CardType.SelectOptionAsync(new SelectOptionValue { Label = value });
            }
            else if (FieldIds.TryGetValue(key, out var id))
            {
                await Page.Locator($"#{id}").FillAsync(value);
            }
            else
            {
                throw new ArgumentException($"Unknown purchase form field: {key}");
            }
        }
        return this;
    }

    /// <summary>The current value of a text field, by the same keys as FillAsync(); the demo pre-fills month and year.</summary>
    public async Task<string> FieldValueAsync(string key) => (await Field(key).InputValueAsync()).Trim();

    /// <summary>The placeholder hint of a text field, by the same keys as FillAsync().</summary>
    public async Task<string> PlaceholderAsync(string key) => (await Field(key).GetAttributeAsync("placeholder") ?? "").Trim();

    private ILocator Field(string key) =>
        FieldIds.TryGetValue(key, out var id) ? Page.Locator($"#{id}") : throw new ArgumentException($"Unknown purchase form field: {key}");

    public Task SetRememberMeAsync(bool ticked) => RememberMe.SetCheckedAsync(ticked);

    public Task<bool> IsRememberMeTickedAsync() => RememberMe.IsCheckedAsync();

    public async Task<ConfirmationPage> PurchaseAsync()
    {
        await PurchaseButton.ClickAsync();
        return await new ConfirmationPage(Page).WaitForLoadAsync();
    }
}
