using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespcae;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        private List<Employee> employees = new List<Employee>();
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {
            DGVemp.ColumnCount = 4;

            DGVemp.Columns[0].Name = "Employee ID";
            DGVemp.Columns[1].Name = "First Name";
            DGVemp.Columns[2].Name = "Last Name";
            DGVemp.Columns[3].Name = "Position";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee
           (
            TBXeID.Text,
            TBXfName.Text,
            TBXlName.Text,
            TBXpos.Text
           );

            DGVemp.Rows.Add(
             emp.EmployeeId,
             emp.FirstName,
             emp.LastName,
             emp.Position
            );

            TBXeID.Clear();
            TBXfName.Clear();
            TBXlName.Clear();
            TBXpos.Clear();

        }
    }
}
