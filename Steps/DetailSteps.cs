using BlazeDemoTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace BlazeDemoTests.Steps;

/// <summary>Results table details, purchase form defaults and the confirmation page's JSON block.</summary>
[Binding]
public sealed class DetailSteps
{
    private readonly ScenarioState _state;

    public DetailSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I follow the brand link on the confirmation page")]
    public async Task WhenIFollowTheBrandLinkOnTheConfirmationPage() => _state.Home = await _state.RequireConfirmation().GoHomeAsync();

    [Then("the results table has the columns:")]
    public async Task ThenTheResultsTableHasTheColumns(DataTable table) =>
        Assert.That(await _state.RequireFlights().ColumnHeadersAsync(), Is.EqualTo(ScenarioState.Column(table)), "Results table headers");

    [Then("the airlines listed are:")]
    public async Task ThenTheAirlinesListedAre(DataTable table) =>
        Assert.That(await _state.RequireFlights().AirlinesAsync(), Is.EqualTo(ScenarioState.Column(table)), "Airlines");

    [Then("the purchase form field {string} is {string}")]
    public async Task ThenThePurchaseFormFieldIs(string field, string value) =>
        Assert.That(await _state.RequirePurchase().FieldValueAsync(field), Is.EqualTo(value), $"Purchase form field {field}");

    [Then("Remember me is not ticked")]
    public async Task ThenRememberMeIsNotTicked() => Assert.That(await _state.RequirePurchase().IsRememberMeTickedAsync(), Is.False, "Remember me ticked");

    [Then("the purchase form placeholders are:")]
    public async Task ThenThePurchaseFormPlaceholdersAre(DataTable table)
    {
        var purchase = _state.RequirePurchase();
        foreach (var (field, hint) in ScenarioState.KeyValues(table))
        {
            Assert.That(await purchase.PlaceholderAsync(field), Is.EqualTo(hint), $"Placeholder of {field}");
        }
    }

    /// <summary>Table: JSON key -> confirmation table row whose value it must equal.</summary>
    [Then("the confirmation JSON matches the table for:")]
    public async Task ThenTheConfirmationJsonMatchesTheTableFor(DataTable table)
    {
        var page = _state.RequireConfirmation();
        var details = await page.DetailsAsync();
        foreach (var (jsonKey, row) in ScenarioState.KeyValues(table))
        {
            Assert.That(await page.JsonValueAsync(jsonKey), Is.EqualTo(details[row]), $"{jsonKey} vs table row {row}");
        }
    }

    [Then("the confirmation JSON amount and currency make up the Amount")]
    public async Task ThenTheConfirmationJsonAmountAndCurrencyMakeUpTheAmount()
    {
        var page = _state.RequireConfirmation();
        var amount = await page.JsonValueAsync("amount") + " " + await page.JsonValueAsync("currency");
        Assert.That(amount, Is.EqualTo((await page.DetailsAsync())["Amount"]), "Amount");
    }

    [Then("the confirmation JSON links point at the authorization id")]
    public async Task ThenTheConfirmationJsonLinksPointAtTheAuthorizationId()
    {
        var page = _state.RequireConfirmation();
        var id = (await page.DetailsAsync())["Id"];
        var links = await page.JsonLinksAsync();
        Assert.That(links, Is.Not.Empty, "No links in confirmation JSON");
        foreach (var link in links)
        {
            Assert.That(link, Does.Contain(id), $"Link {link} does not reference id {id}");
        }
    }
}
