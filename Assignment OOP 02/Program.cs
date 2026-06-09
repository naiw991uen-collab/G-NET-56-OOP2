using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_OOP_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 Part01

            // a) Identify at least two problems with this design from an encapsulation perspective.
            // Problem 1 (Public Fields): The fields Owner and Balance are declared as public,
            // allowing external code to access and modify them directly, which violates encapsulation.
            // Problem 2(Lack of Validation): There is no data validation.
            // External code can change the Balance to an invalid value(like a negative number),
            // and the Withdraw method doesn't check if there are sufficient funds before modifying the balance

            // b) Describe how you would fix this class to follow proper encapsulation principles.
            // Change the fields (Owner and Balance) from public to private.
            // Create public properties with get and set accessors to encapsulate the fields.
            // For the Balance, make the set accessor private (public double Balance { get; private set; }) so it cannot be modified directly from outside.
            // Add validation logic inside the Withdraw method to check if the amount is positive and if there are sufficient funds before altering the balance.

            // c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
            // 1-Breaking Changes (Tight Coupling): If we directly expose fields and later change a field's
            // name or type, it will break external code or applications using our DLL,
            // forcing them to rewrite their code. Properties prevent this by providing a stable interface.
            // 2-No Control/Validation: Public fields allow external code to modify data directly
            // without any restrictions, meaning we cannot enforce validation rules (e.g., preventing a negative balance).
            // 3-Violation of OOP Principles: It violates the core concept of encapsulation,
            // which states that an object's internal state should be hidden and
            // only modified through controlled methods or properties.


            #endregion


            #region Question02 Part01

            //  What is the difference between a field and a property in C#
            // Field: It represents direct data storage in memory.
            // It offers no validation for the data.
            // Exposing it directly breaks encapsulation in OOP.
            // Property: It provides controlled access to the internal data. 
            // It can validate data before reading or writing.
            // It enforces encapsulation.

            //  Can a property contain logic
            //Yes, absolutely.Properties can contain logic inside their get and set block


            //Give an example of a read-only property that returns a calculated value.
            //Rectangle rectangle = new Rectangle(4.6, 5.5);
            //Console.WriteLine(rectangle.Area);



            #endregion


            #region Question03 Part01
            // a) What is `this[int index]` called? Explain its purpose.
            // `this[int index]` called: indexer
            // Its purpose is to allow instances (objects) of a class to be indexed just like arrays, providing a clean.

            // b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
            //  if someone writes `register[10] = "Ali" It will throw an "IndexOutOfRangeException" at runtime because the array size is only 5 (indexes 0 to 4)
            // // To make it safer, add validation inside the get and set accessors to check if the index is within the valid range.

            // c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
            // Answer: Yes, a class can have multiple indexers through "Indexer Overloading"
            // Useful Example: A "StudentRegister" class can have one indexer that accepts an 'int' 
            // and another indexer that accepts a 'string'.


            #endregion


            #region Question04 Part01
            // a) What does the `static` keyword mean on `TotalOrders`?
            // How is it different from the `Item` field?

            // The `static` keyword means that `TotalOrders` belongs to the class itself rather than to any specific instance (object).
            // Difference: TotalOrders (Static) has only ONE copy shared across all instances of the class.
            // Item (Non-static) has a separate, independent copy for each individual object created.

            // b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
            //No, a static method cannot access the non -static `Item` field directly.
            // because Static members are loaded before any instance objects are created.
            // Since a static method executes on the class level,  it doesn't know which specific object's `Item` field it should access


            #endregion

        }
    }
}
