using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodsAndObjectsAssignment
{
    class Person
    {
        //property for FirstName
        public string FirstName { get; set; }
        //LastName Property
        public string LastName { get; set; }
        //void method
        public void  SayName() {
            Console.WriteLine($"Name: [{FirstName} {LastName}]");
        }
    }
}
