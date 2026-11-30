using System.Text.RegularExpressions;
using BlazeDemoTests.Pages;
using BlazeDemoTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace BlazeDemoTests.Steps;

[Binding]
public sealed partial class SearchSteps
{
    private readonly ScenarioState _state;

    public SearchSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open the travel agency")]
    public async Task GivenIOpenTheTravelAgency()
    {
        _state.Home = await new HomePage(_state.Page).OpenAsync();
    }

    [Given("I search flights from {string} to {string}")]
    [When("I search flights from {string} to {string}")]
    public async Task WhenISearchFlightsFromTo(string from, string to)
    {
        _state.Flights = await _state.RequireHome().FindFlightsAsync(from, to);
    }

    [Then("the departure cities are:")]
    public async Task ThenTheDepartureCitiesAre(DataTable table)
    {
        Assert.That(await _state.RequireHome().DepartureCitiesAsync(), Is.EqualTo(ScenarioState.Column(table)), "Departure cities");
    }

    [Then("the destination cities are:")]
    public async Task ThenTheDestinationCitiesAre(DataTable table)
    {
        Assert.That(await _state.RequireHome().DestinationCitiesAsync(), Is.EqualTo(ScenarioState.Column(table)), "Destination cities");
    }

    [Then("I see the heading {string}")]
    public async Task ThenISeeTheHeading(string heading)
    {
        Assert.That(await _state.RequireFlights().HeadingAsync(), Is.EqualTo(heading), "Results heading");
    }

    [Then("I see {int} flights")]
    public async Task ThenISeeFlights(int count)
    {
        Assert.That(await _state.RequireFlights().FlightCountAsync(), Is.EqualTo(count), "Flights listed");
    }

    [Then("every flight has a flight number, an airline, departure and arrival times and a price")]
    public async Task ThenEveryFlightHasAllColumns()
    {
        var flights = await _state.RequireFlights().FlightsAsync();
        Assert.That(flights, Is.Not.Empty, "At least one flight");
        foreach (var f in flights)
        {
            var row = string.Join(" | ", f);
            Assert.Multiple(() =>
            {
                Assert.That(f, Has.Count.EqualTo(5), $"Columns in {row}");
                Assert.That(f[0], Does.Match(@"^\d+$"), $"Flight number: {row}");
                Assert.That(f[1], Is.Not.Empty, $"Airline: {row}");
                Assert.That(f[2], Does.Match(@"^\d{1,2}:\d{2} [AP]M$"), $"Departs: {row}");
                Assert.That(f[3], Does.Match(@"^\d{1,2}:\d{2} [AP]M$"), $"Arrives: {row}");
                Assert.That(f[4], Does.Match(@"^\$\d+\.\d{2}$"), $"Price: {row}");
            });
        }
    }
}
