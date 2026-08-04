namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            //a) What is the difference between a class and a struct?
            //Class : is a reference type (each copy is a reference to an object on the heap), can have inheritance and is allocated on the heap
            //Struct : is a value type (each copy is independent), cannot have inheritance and is allocated on the stack

            //b) Why are classes more suitable than structs for large applications?
            //Classes are more suitable for large applications because they are reference types, which means they can be passed around without creating copies of the entire object (This can lead to better performance and memory usage less than Struct)

            #endregion

            #region Question02
            /*

              a) Which class is the parent class?
              Shipment Class

              b) Which class is the child class?
              ExpressShipment Class

              c) What members are inherited by ExpressShipment?
              TrackingCode 

              d) Why is inheritance better than duplicating the same code in multiple classes?
              Inheritance allows for code reuse (Code Reusability), making the code more maintainable and easier to understand and reduce rebeating code in multiple classes
              */


            #endregion

            #endregion
        }
    }
}
