// Create an employee object and store it as the interface type to demonstrate polymorphism.
IQuittable quittableEmployee = new Employee(1, "Ada", "Lovelace");

// Call the interface method through the interface reference.
quittableEmployee.Quit();
