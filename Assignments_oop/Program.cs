namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            //a. What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            /*
             Here DeliveryAddress is struct so when a DeliveryAddress variable is copied into another variable a new copy of the data is created
            If the copy is modified it does not affect the original variable (struct is a value type)
            */

            //b. What happens when a Customer variable is copied into another variable and one variable modifies the object?
            /*
             Here Customer is class so when a Customer variable is copied into another variable both variables point to the same object in memory
            If one variable modifies the object the changes are reflected in both variables (class is a reference type)
            */
            #endregion
            #endregion

            #region Part01
            #region Question02

            //a) Identify at least three problems with this design from an encapsulation perspective.
            /*
             1. The fields of the class are public which allows direct access to the internal state of the object
             2. There are no getter or setter methods to control access to the fields
             3. The class does not enforce any validation or constraints on the data being set
             */

            //b) How can private fields and public properties improve this design?

            /*
             public field allow anyone to control the internal objects, But private field can encapsulate internal objects
            
            properties can make validation and control access (Setters and Getters)

            */
            #endregion
            #endregion

        }
    }
}
