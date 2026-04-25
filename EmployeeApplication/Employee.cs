using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNamespcae
{
    public class Employee
    {
        private string employeeId;
        private string firstName;
        private string lastName;
        private string position;


        public string EmployeeId
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string Position
        {
            get { return position; }
            set { position = value; }
        }

        public Employee()
        {
            this.employeeId = "";
            this.firstName = "";
            this.lastName = "";
            this.position = "";
        }
        public Employee(string employeeId, string firstName, string lastName, string position)
        {
            EmployeeId = employeeId;
            FirstName = firstName;
            LastName = lastName;
            Position = position;
        }

    }
}
