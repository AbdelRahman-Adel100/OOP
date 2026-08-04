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

            #endregion
        }
    }
}
