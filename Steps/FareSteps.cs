using System.Globalization;
using BlazeDemoTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace BlazeDemoTests.Steps;

[Binding]
public sealed class FareSteps
{
    private readonly ScenarioState _state;
    private string? _pageTitle;

    public FareSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I choose the cheapest flight")]
    public async Task WhenIChooseTheCheapestFlight()
    {
        var flights = _state.RequireFlights();
        _state.Purchase = await flights.ChooseFlightAsync(await flights.CheapestFlightIndexAsync());
    }

    [When("I open the destination of the week")]
    public async Task WhenIOpenTheDestinationOfTheWeek() => _pageTitle = await _state.RequireHome().OpenDestinationOfTheWeekAsync();

    [When("I follow the Travel The World link")]
    public async Task WhenIFollowTheTravelTheWorldLink() => _state.Home = await _state.RequireFlights().GoHomeAsync();

    [Then("every fare is a positive amount with two decimals")]
    public async Task ThenEveryFareIsAPositiveAmountWithTwoDecimals()
    {
        var fares = await _state.RequireFlights().FaresAsync();
        Assert.That(fares, Is.Not.Empty);
        foreach (var fare in fares)
        {
            Assert.That(fare, Does.Match(@"^\d+\.\d{2}$"), "Fare format");
            Assert.That(decimal.Parse(fare, CultureInfo.InvariantCulture), Is.GreaterThan(0), "Fare positive");
        }
    }

    [Then("the total cost equals the price plus the fees and taxes")]
    public async Task ThenTheTotalCostEqualsThePricePlusTheFeesAndTaxes()
    {
        var summary = await _state.RequirePurchase().SummaryAsync();
        var price = decimal.Parse(summary["Price"], CultureInfo.InvariantCulture);
        var fees = decimal.Parse(summary["Arbitrary Fees and Taxes"], CultureInfo.InvariantCulture);
        var total = decimal.Parse(summary["Total Cost"], CultureInfo.InvariantCulture);
        Assert.That(total, Is.EqualTo(price + fees), "Total Cost vs Price + Fees");
    }

    [Then("the page title is {string}")]
    public void ThenThePageTitleIs(string title) => Assert.That(_pageTitle, Is.EqualTo(title));

    [Then("I am back on the search page")]
    public async Task ThenIAmBackOnTheSearchPage() => Assert.That(await _state.RequireHome().DepartureCitiesAsync(), Does.Contain("Boston"));
}
