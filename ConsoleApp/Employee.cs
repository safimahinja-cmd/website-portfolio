// Define an employee type that implements the IQuittable contract.
public class Employee : IQuittable
{
    // Store the employee's identifier.
    public int Id { get; }

    // Store the employee's first name.
    public string FirstName { get; }

    // Store the employee's last name.
    public string LastName { get; }

    // Initialize employee data when creating a new employee instance.
    public Employee(int id, string firstName, string lastName)
    {
        // Assign the identifier argument to the Id property.
        Id = id;

        // Assign the first-name argument to the FirstName property.
        FirstName = firstName;

        // Assign the last-name argument to the LastName property.
        LastName = lastName;
    }

    // Implement the interface method in a reasonable way by printing a message.
    public void Quit()
    {
        // Write a message to indicate the employee is quitting.
        Console.WriteLine($"Employee #{Id} ({FirstName} {LastName}) has submitted a resignation.");
    }
}
