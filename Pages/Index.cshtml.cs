// Import MvC features like BindProperty
using Microsoft.AspNetCore.Mvc;

// Import Razor Pages functionality
using Microsoft.AspNetCore.Mvc.RazorPages;

// Import our custom Expense model
using PocketTrack.Models;

// Organize the class inside the Pages namespace
namespace PocketTrack.Pages;

// Inherit Razor Pages functionality
public class IndexModel : PageModel
{
    // Store expenses in memory across request
    private static readonly List<Expense> expenses = new();

    // Allow the frontend to access the expense list
    public List<Expense> Expenses => expenses;

    // Receive expense data from the HTML form
    [BindProperty]
    public Expense NewExpense { get; set; } = new();

    // Execute when the user visits the page
    public void OnGet()
    {
        // Add sample data only if the list is empty
        if (expenses.Count == 0)
        {
            // Create and add the first expense
            expenses.Add(new Expense
            {
                Id = 1,
                Description = "Spotify",
                Amount = 12.99m,
                Category = "Entertainment"
            });

            // Create and add the second expense
            expenses.Add(new Expense
            {
                Id = 2,
                Description = "Walmart",
                Amount = 45.50m,
                Category = "Groceries"
            });
            
        }
    }
}
