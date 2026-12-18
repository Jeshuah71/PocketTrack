// Organize our data models
namespace PocketTrack.Models;

// Represent a single expense
public class Expense
{
    // Unique identifier for the expense
    public int Id { get; set; }

    // Name or description of the purchase
    public string Description { get; set; } = "";

    // Monetary value of the expense
    public decimal Amount { get; set; }

    // Type of expense
    public string Category { get; set; } = "";

    // Default to today's date
    public DateTime Date { get; set; } = DateTime.Today;
}
