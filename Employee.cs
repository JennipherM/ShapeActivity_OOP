using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeApp {

    interface IManager
    {
        void fireEmployee(Employee otherPerson);
        void runPayroll();
        void callMeeting();
        void hireEmployee();
    }

    interface IPointOfSale
    {
        void runRegister();
        void runReturn();
        void runRefund();
    }

    internal class Employee : IManager, IPointOfSale
    {
        private string firstName;
        private string lastName;

        public Employee(string FirstName, string LastName)
        {
            firstName = FirstName;
            lastName = LastName;
        }
        public void fireEmployee(Employee otherPerson)
        {
            Console.WriteLine($"{otherPerson.firstName} {otherPerson.lastName} has been fired");
        }
        public void runPayroll()
        {
        }
        public void callMeeting()
        {
        }
        public void hireEmployee()
        {
        }
        public void runRegister()
        {

        }
        public void runReturn()
        {
        }
        public void runRefund()
        {

        }
    }
}
