// Ticket Price Calculator
Console.WriteLine("Ticket Price Calculator");
Console.Write("Enter your age: ");

// Read user input and convert to integer
if (int.TryParse(Console.ReadLine(), out int age))
{
    // Check if age is valid (positive number)
    if (age >= 0)
    {
        // Determine ticket price
        const double regularPrice = 10.0;
        const double discountedPrice = 7.0;
        double ticketPrice;

        if (age <= 12 || age >= 65)
        {
            ticketPrice = discountedPrice;
            Console.WriteLine($"You qualify for a discounted ticket!");
        }
        else
        {
            ticketPrice = regularPrice;
        }

        Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
    }
    else
    {
        Console.WriteLine("Please enter a valid age (0 or above).");
    }
}
else
{
    Console.WriteLine("Invalid input. Please enter a numerical age.");
}