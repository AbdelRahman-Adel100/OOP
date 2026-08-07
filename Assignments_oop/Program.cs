namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 Part01
            //Q1  Overloading, Overriding, and Binding
            /*   
               a)  What is the difference between Method Overloading and Method Overriding

                Overloading : A class can have multiple methods with the same name but different parameters (different type, number, or order of parameters)
                Overriding : is a feature that allows a child class to provide a specific implementation of a method that is already defined in its parent class

               b)  What is the difference between Static Binding and Dynamic Binding?

                Static Binding : The method is determined at [compile time] based on the reference type (Early Binding)
                Dynamic Binding : The method is determined at [runtime] based on the actual object type (Late Binding)
            */
            #endregion
            #region Question02 Part01
            //Q2 Sealed Classes and Methods
            /*
             a)  What is the purpose of the sealed keyword when applied to a class?
            it prevents other classes from inheriting from the sealed class

            b)  What is the difference between a sealed class and a sealed method?
            A sealed class cannot be inherited by other classes
            A sealed method cannot be overridden

            c)  Can a sealed method be overridden? Why?
            No, a sealed method cannot be overridden because it is marked as final and cannot be modified in derived classes

             */

            #endregion
        }
    }
}
