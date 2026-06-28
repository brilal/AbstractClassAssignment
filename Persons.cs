using System;

namespace AbstractClassAssignment
{
    // This is an abstract class, meaning it cannot be instantiated.
    // It provides a base structure for other classes to inherit from.
    public abstract class Person
    {
        // Two string properties for the person's first and last name.
        public string firstName { get; set; }
        public string lastName { get; set; }

        // Abstract method: no implementation here.
        // Any class that inherits Person MUST implement this method.
        public abstract void SayName();
    }
}
