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

    // Start after the two sample expense IDs
    private static int nextId = 1;

    // Execute when the user visits the page
    public void OnGet()
    {
    }

    // Handle the Add Expense form submission
    public IActionResult OnPostAdd()
    {
        // Stop if the submitted data is invalid
        if(!ModelState.IsValid)
        {
            return Page();
        }

        // Validate the expense amount
        if (NewExpense.Amount <= 0)
        {
            ModelState.AddModelError(
                "NewExpense.Amount",
                "Amount must be greater than zero."
            );

            return Page();
        }

        // Assign a unique ID and increment the counter
        NewExpense.Id = nextId++;

        // Add the new expense to our list
        expenses.Add(NewExpense);

        // Reload the page to prevent duplicate submissions on refresh
        return RedirectToPage();
    }

    // Handle the Delete button submission
    public IActionResult OnPostDelete(int id)
    {
        // Find the expense with the matching ID
        var expense = expenses.FirstOrDefault(e => e.Id == id);

        // Check if the expense exists
        if (expense != null)
        {
            // Remove the expense from the list
            expenses.Remove(expense);
        }

        // Reload the page with the updated list
        return RedirectToPage();
    }
}
