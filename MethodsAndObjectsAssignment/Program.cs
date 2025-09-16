namespace MethodsAndObjectsAssignment
{
    class program
    {

        public static void Main(string[] args)
        {
            // Create an instance of the Person class
            Person person1 = new Person();
            person1.FirstName = "John";
            person1.LastName = "Doe";
            person1.SayName();


            // Create another instance of the Employee class

            Employee employee1 = new Employee();
            employee1.FirstName = "Sample";
            employee1.LastName = "Student";

            employee1.SayName();



        }

    }
}