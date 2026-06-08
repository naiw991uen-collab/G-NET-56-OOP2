using System.ComponentModel.DataAnnotations;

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
        }
    }
}
