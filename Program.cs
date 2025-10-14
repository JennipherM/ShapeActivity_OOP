using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Square myGenericSquare = new Square(5.0f);

            float resultsOfArea = myGenericSquare.areaOfShape();

            myGenericSquare.printName();

            Console.WriteLine(resultsOfArea);


            Employee employee1 = new Employee("John", "Doe");
            Employee employee2 = new Employee("Jane", "Smith");

            employee1.fireEmployee(employee2);
        }
    }
}
