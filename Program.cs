/* Division Program
    Created by Aaron Davison
    Takes in two numbers and divides
*/

// Ask User for #
Console.Write("Enter a number: ");

// Take in a string and convert
int x = Convert.ToInt32(Console.ReadLine());

// Ask for another number #
Console.Write("Enter a number: ");

// Take in a string and convert
int y = Convert.ToInt32(Console.ReadLine());

// Use and IF Statement to see if y is = 0
if (y == 0) // Compares y to 0
{
    // Tell the user they cannot divide by 0 and exit
    Console.WriteLine("You cannot divide by zero");
    Console.WriteLine("Program ended");
}
// If y is NOT zero (aka the only other option)
else
{
    // Create a variable, z, and set it =  to x / y
    int z = x / y;
    // Console.WriteLine(z)
    Console.WriteLine(z);
}