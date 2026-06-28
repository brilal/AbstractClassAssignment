using System;

namespace AbstractClassAssignment
{
    // Employee inherits from Person.
    // Because Person has an abstract method, Employee MUST override it.
    public class Employee : Person
    {
        // This method provides the actual implementation of SayName().
        public override void SayName()
        {
            Console.WriteLine("Name: " + firstName + " " + lastName);
        }
    }
}
