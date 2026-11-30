using BlazeDemoTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace BlazeDemoTests.Steps;

[Binding]
public sealed class BookingSteps
{
    private readonly ScenarioState _state;

    public BookingSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I choose flight {int}")]
    [When("I choose flight {int}")]
    public async Task WhenIChooseFlight(int index)
    {
        _state.Purchase = await _state.RequireFlights().ChooseFlightAsync(index);
    }

    [When("I purchase the flight with:")]
    public async Task WhenIPurchaseTheFlightWith(DataTable table)
    {
        var purchase = await _state.RequirePurchase().FillAsync(ScenarioState.KeyValues(table));
        _state.Confirmation = await purchase.PurchaseAsync();
    }

    [When("I purchase the flight with an empty form")]
    public async Task WhenIPurchaseTheFlightWithAnEmptyForm()
    {
        _state.Confirmation = await _state.RequirePurchase().PurchaseAsync();
    }

    [When("I tick Remember me")]
    public Task WhenITickRememberMe() => _state.RequirePurchase().SetRememberMeAsync(true);

    [Then("I see the reservation message {string}")]
    public async Task ThenISeeTheReservationMessage(string fragment)
    {
        Assert.That(await _state.RequirePurchase().HeadingAsync(), Does.Contain(fragment));
    }

    /// <summary>The demo always shows the same static summary, so only the presence of the fields is asserted.</summary>
    [Then("the reservation summary shows the airline, flight number, price and total cost")]
    public async Task ThenTheReservationSummaryShowsTheFields()
    {
        var summary = await _state.RequirePurchase().SummaryAsync();
        foreach (var key in new[] { "Airline", "Flight Number", "Price", "Total Cost" })
        {
            Assert.That(summary.TryGetValue(key, out var value) && value.Length > 0, Is.True, $"{key} in summary");
        }
        Assert.That(summary["Total Cost"], Does.Match(@"^\d+(\.\d+)?$"), "Total Cost");
    }

    [Then("the card types are:")]
    public async Task ThenTheCardTypesAre(DataTable table)
    {
        Assert.That(await _state.RequirePurchase().CardTypesAsync(), Is.EqualTo(ScenarioState.Column(table)), "Card types");
    }

    [Then("Remember me is ticked")]
    public async Task ThenRememberMeIsTicked()
    {
        Assert.That(await _state.RequirePurchase().IsRememberMeTickedAsync(), Is.True, "Remember me ticked");
    }

    [Then("I see the confirmation {string}")]
    public async Task ThenISeeTheConfirmation(string title)
    {
        Assert.That(await _state.RequireConfirmation().TitleAsync(), Is.EqualTo(title), "Confirmation title");
    }

    [Then("the confirmation shows:")]
    public async Task ThenTheConfirmationShows(DataTable table)
    {
        var details = await _state.RequireConfirmation().DetailsAsync();
        foreach (var (key, value) in ScenarioState.KeyValues(table))
        {
            Assert.That(details.GetValueOrDefault(key), Is.EqualTo(value), key);
        }
    }

    [Then("the confirmation has a numeric Id and a Date")]
    public async Task ThenTheConfirmationHasANumericIdAndADate()
    {
        var details = await _state.RequireConfirmation().DetailsAsync();
        Assert.Multiple(() =>
        {
            Assert.That(details.GetValueOrDefault("Id", ""), Does.Match(@"^\d+$"), "Id");
            Assert.That(details.GetValueOrDefault("Date", ""), Is.Not.Empty, "Date present");
        });
    }
}
