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

        }
    }
}
