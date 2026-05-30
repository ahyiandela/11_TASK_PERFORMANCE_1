using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMPLOYEEAPPLICATION12345678
{
    public partial class FrmComputeSalary : Form
    {
        public FrmComputeSalary()
        {
            InitializeComponent();
        }

private void button1_Click(object sender, EventArgs e)
        {
         
        
           
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtJobTitle.Text) ||
                string.IsNullOrWhiteSpace(txtRatePerHour.Text) ||
                string.IsNullOrWhiteSpace(txtHoursWorked.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

         
            if (!double.TryParse(txtRatePerHour.Text, out double rate))
            {
                MessageBox.Show("Invalid Rate per Hour.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRatePerHour.Focus();
                return;
            }

            if (!int.TryParse(txtHoursWorked.Text, out int hours))
            {
                MessageBox.Show("Invalid Hours Worked.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
                return;
            }

            if (hours < 0 || rate < 0)
            {
                MessageBox.Show("Hours and Rate must not be negative.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            PartTimeEmployee emp = new PartTimeEmployee(
                txtFirstName.Text,
                txtLastName.Text,
                txtDepartment.Text,
                txtJobTitle.Text
            );

           
            emp.ComputeSalary(hours, rate);

           
            lblFirstName.Text = "First name: " + emp.FirstName;
            lblLastName.Text = "Last name: " + emp.LastName;
            lblBasicSalary.Text = "Basic Salary: " + emp.GetSalary().ToString("F2");
        }
    }
    }
 