// Grade Calculator
Console.WriteLine("Grade Calculator");
Console.Write("Enter your numerical grade (0-100): ");

// Read user input and convert to integer
if (int.TryParse(Console.ReadLine(), out int grade))
{
    // Check if grade is within valid range
    if (grade >= 0 && grade <= 100)
    {
        // Determine letter grade
        string letterGrade;
        if (grade >= 90)
        {
            letterGrade = "A";
        }
        else if (grade >= 80)
        {
            letterGrade = "B";
        }
        else if (grade >= 70)
        {
            letterGrade = "C";
        }
        else if (grade >= 60)
        {
            letterGrade = "D";
        }
        else
        {
            letterGrade = "F";
        }

        Console.WriteLine($"Your letter grade is: {letterGrade}");
    }
    else
    {
        Console.WriteLine("Please enter a grade between 0 and 100.");
    }
}
else
{
    Console.WriteLine("Invalid input. Please enter a numerical grade.");
}
