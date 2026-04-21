using System;
using System.Windows.Forms;

namespace Yokoe_IT201WM_Midterm_LabActivity1
{
    public partial class PayslipForm : Form
    {
        public PayslipForm(
            string employeeCode,
            string employeeName,
            string department,
            string payPeriod,
            double basicIncome,
            double honorariumIncome,
            double otherIncome,
            double grossIncome,
            double sssContribution,
            double philhealthContribution,
            double pagibigContribution,
            double incomeTaxContribution,
            double sssLoan,
            double pagibigLoan,
            double facultySavingsDeposit,
            double facultySavingsLoan,
            double salaryLoans,
            double otherLoans,
            double totalDeductions,
            double netIncome)
        {
            InitializeComponent();
            DisplayPayslip(employeeCode, employeeName, department, payPeriod, 
                           basicIncome, honorariumIncome, otherIncome, grossIncome,
                           sssContribution, philhealthContribution, pagibigContribution, 
                           incomeTaxContribution, sssLoan, pagibigLoan, 
                           facultySavingsDeposit, facultySavingsLoan, salaryLoans, 
                           otherLoans, totalDeductions, netIncome);
        }

        private void DisplayPayslip(
            string employeeCode,
            string employeeName,
            string department,
            string payPeriod,
            double basicIncome,
            double honorariumIncome,
            double otherIncome,
            double grossIncome,
            double sssContribution,
            double philhealthContribution,
            double pagibigContribution,
            double incomeTaxContribution,
            double sssLoan,
            double pagibigLoan,
            double facultySavingsDeposit,
            double facultySavingsLoan,
            double salaryLoans,
            double otherLoans,
            double totalDeductions,
            double netIncome)
        {
            Company.Text = "Lyceum of the Philippines University Cavite";
            Department.Text = department;
            EmployeeNum.Text = employeeCode;
            Paydate.Text = payPeriod;
            CEN.Text = employeeName;
            PayDate2.Text = payPeriod;

            BP.Text = "₱" + basicIncome.ToString("F2");
            OT.Text = "₱0.00";
            Hono.Text = "₱" + honorariumIncome.ToString("F2");
            HA.Text = "₱0.00";
            SubsLab.Text = "₱0.00";
            Tardy.Text = "₱0.00";

            WithTax.Text = "₱" + incomeTaxContribution.ToString("F2");
            SSSCon.Text = "₱" + sssContribution.ToString("F2");
            HDMFCon.Text = "₱" + pagibigContribution.ToString("F2");
            PhilCon.Text = "₱" + philhealthContribution.ToString("F2");
            WispCon.Text = "₱0.00";

            TEarn.Text = "₱" + grossIncome.ToString("F2");
            Deductions.Text = "₱" + totalDeductions.ToString("F2");
            Overtine.Text = "₱" + otherIncome.ToString("F2");
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
