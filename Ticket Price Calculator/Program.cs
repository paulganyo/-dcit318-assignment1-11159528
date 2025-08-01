using System;

class Program
{
    static void Main()
    {
        // Constants for ticket prices
        const decimal REGULAR_PRICE = 10.00m;
        const decimal DISCOUNTED_PRICE = 7.00m;
        
        // Display welcome message
        Console.WriteLine("=== Movie Theater Ticket Calculator ===");
        Console.WriteLine("Regular Price: GHC10");
        Console.WriteLine("Discounted Price (Children ≤12 & Seniors ≥65): GHC7");
        Console.WriteLine();
        
        // Prompt user for age
        Console.Write("Please enter your age: ");
        
        try
        {
            // Read and parse the age input
            int age = int.Parse(Console.ReadLine());
            
            // Validate age input
            if (age < 0)
            {
                Console.WriteLine("Error: Age cannot be negative. Please enter a valid age.");
                return;
            }
            
            // Calculate ticket price based on age
            decimal ticketPrice;
            string category;
            
            if (age <= 12)
            {
                ticketPrice = DISCOUNTED_PRICE;
                category = "Child";
            }
            else if (age >= 65)
            {
                ticketPrice = DISCOUNTED_PRICE;
                category = "Senior Citizen";
            }
            else
            {
                ticketPrice = REGULAR_PRICE;
                category = "Adult";
            }
            
            // Display the results
            Console.WriteLine();
            Console.WriteLine("=== Ticket Information ===");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Category: {category}");
            Console.WriteLine($"Ticket Price: GHC{ticketPrice:F2}");
            
            // Display discount message if applicable
            if (ticketPrice == DISCOUNTED_PRICE)
            {
                decimal savings = REGULAR_PRICE - DISCOUNTED_PRICE;
                Console.WriteLine($"You saved: GHC{savings:F2}!");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid number for age.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error: The age entered is too large. Please enter a reasonable age.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
