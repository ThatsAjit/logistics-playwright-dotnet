using BlazeDemoTests.Pages;
using Microsoft.Playwright;
using Reqnroll;

namespace BlazeDemoTests.Support;

/// <summary>
/// State shared between step classes within one scenario. Reqnroll's context injection creates
/// a fresh instance per scenario and passes it to every binding class that takes it in its constructor.
/// </summary>
public class ScenarioState
{
    public IPage Page { get; set; } = null!;
    public HomePage? Home { get; set; }
    public FlightsPage? Flights { get; set; }
    public PurchasePage? Purchase { get; set; }
    public ConfirmationPage? Confirmation { get; set; }

    /// <summary>Messages from every JS alert raised during the scenario, most recent last.</summary>
    public List<string> Alerts { get; } = new();

    public HomePage RequireHome() => Home ?? throw new InvalidOperationException("The travel agency has not been opened in this scenario.");
    public FlightsPage RequireFlights() => Flights ?? throw new InvalidOperationException("No flight search has been made.");
    public PurchasePage RequirePurchase() => Purchase ?? throw new InvalidOperationException("No flight has been chosen.");
    public ConfirmationPage RequireConfirmation() => Confirmation ?? throw new InvalidOperationException("No purchase has been made.");

    /// <summary>Single-column table: Reqnroll treats the first row as a header, so include it.</summary>
    public static List<string> Column(DataTable table)
    {
        var list = new List<string> { table.Header.First() };
        list.AddRange(table.Rows.Select(r => r[0]));
        return list;
    }

    /// <summary>Two-column key/value table: Reqnroll treats the first row as a header, so include it.</summary>
    public static Dictionary<string, string> KeyValues(DataTable table)
    {
        var map = table.Rows.ToDictionary(r => r[0], r => r[1]);
        map[table.Header.ElementAt(0)] = table.Header.ElementAt(1);
        return map;
    }
}
