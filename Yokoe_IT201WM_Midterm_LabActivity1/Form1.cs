using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yokoe_IT201WM_Midterm_LabActivity1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CGI.Click += CGI_Click;
            CNI.Click += CNI_Click;
            Save.Click += Save_Click;
            UPD.Click += UPD_Click;
            New.Click += New_Click;
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void CGI_Click(object sender, EventArgs e)
        {
            double ratePerHourBasic = 0;
            double numOfHoursBasic = 0;
            double ratePerHourHonorarium = 0;
            double numOfHoursHonorarium = 0;
            double ratePerHourOther = 0;
            double numOfHoursOther = 0;

            if (!double.TryParse(RPH.Text, out ratePerHourBasic))
                ratePerHourBasic = 0;
            if (!double.TryParse(NoHCF.Text, out numOfHoursBasic))
                numOfHoursBasic = 0;
            if (!double.TryParse(hRPH.Text, out ratePerHourHonorarium))
                ratePerHourHonorarium = 0;
            if (!double.TryParse(hNoHCO.Text, out numOfHoursHonorarium))
                numOfHoursHonorarium = 0;
            if (!double.TryParse(oRPH.Text, out ratePerHourOther))
                ratePerHourOther = 0;
            if (!double.TryParse(oNoHCO.Text, out numOfHoursOther))
                numOfHoursOther = 0;

            double basicIncome = ratePerHourBasic * numOfHoursBasic;
            double honorariumIncome = ratePerHourHonorarium * numOfHoursHonorarium;
            double otherIncome = ratePerHourOther * numOfHoursOther;

            ICO.Text = basicIncome.ToString("F2");
            hICO.Text = honorariumIncome.ToString("F2");
            oICO.Text = otherIncome.ToString("F2");

            double grossIncome = basicIncome + honorariumIncome + otherIncome;
            GI.Text = grossIncome.ToString("F2");
        }

        private void CNI_Click(object sender, EventArgs e)
        {
            double grossIncome = 0;
            double sssContribution = 0;
            double philhealthContribution = 0;
            double pagibigContribution = 0;
            double incomeTaxContribution = 0;
            double sssLoan = 0;
            double pagibigLoan = 0;
            double facultySavingsDeposit = 0;
            double facultySavingsLoan = 0;
            double salaryLoans = 0;
            double otherLoans = 0;

            if (!double.TryParse(GI.Text, out grossIncome))
                grossIncome = 0;
            if (!double.TryParse(SSSC.Text, out sssContribution))
                sssContribution = 0;
            if (!double.TryParse(PHC.Text, out philhealthContribution))
                philhealthContribution = 0;
            if (!double.TryParse(PIC.Text, out pagibigContribution))
                pagibigContribution = 0;
            if (!double.TryParse(ITC.Text, out incomeTaxContribution))
                incomeTaxContribution = 0;
            if (!double.TryParse(SSSL.Text, out sssLoan))
                sssLoan = 0;
            if (!double.TryParse(PIL.Text, out pagibigLoan))
                pagibigLoan = 0;
            if (!double.TryParse(FSD.Text, out facultySavingsDeposit))
                facultySavingsDeposit = 0;
            if (!double.TryParse(FSL.Text, out facultySavingsLoan))
                facultySavingsLoan = 0;
            if (!double.TryParse(SL.Text, out salaryLoans))
                salaryLoans = 0;
            if (!double.TryParse(OL.Text, out otherLoans))
                otherLoans = 0;

            double totalDeductions = sssContribution + philhealthContribution + pagibigContribution + 
                                     incomeTaxContribution + sssLoan + pagibigLoan + facultySavingsDeposit + 
                                     facultySavingsLoan + salaryLoans + otherLoans;

            TD.Text = totalDeductions.ToString("F2");

            double netIncome = grossIncome - totalDeductions;
            NI.Text = netIncome.ToString("F2");
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                double basicIncome = 0;
                double honorariumIncome = 0;
                double otherIncome = 0;
                double grossIncome = 0;
                double sssContribution = 0;
                double philhealthContribution = 0;
                double pagibigContribution = 0;
                double incomeTaxContribution = 0;
                double sssLoan = 0;
                double pagibigLoan = 0;
                double facultySavingsDeposit = 0;
                double facultySavingsLoan = 0;
                double salaryLoans = 0;
                double otherLoans = 0;
                double totalDeductions = 0;
                double netIncome = 0;

                double.TryParse(ICO.Text, out basicIncome);
                double.TryParse(hICO.Text, out honorariumIncome);
                double.TryParse(oICO.Text, out otherIncome);
                double.TryParse(GI.Text, out grossIncome);
                double.TryParse(SSSC.Text, out sssContribution);
                double.TryParse(PHC.Text, out philhealthContribution);
                double.TryParse(PIC.Text, out pagibigContribution);
                double.TryParse(ITC.Text, out incomeTaxContribution);
                double.TryParse(SSSL.Text, out sssLoan);
                double.TryParse(PIL.Text, out pagibigLoan);
                double.TryParse(FSD.Text, out facultySavingsDeposit);
                double.TryParse(FSL.Text, out facultySavingsLoan);
                double.TryParse(SL.Text, out salaryLoans);
                double.TryParse(OL.Text, out otherLoans);
                double.TryParse(TD.Text, out totalDeductions);
                double.TryParse(NI.Text, out netIncome);

                PayslipForm payslipForm = new PayslipForm(
                    EmpNum.Text,
                    FN.Text + " " + MN.Text + " " + SN.Text,
                    Dept.Text,
                    PD.Text,
                    basicIncome,
                    honorariumIncome,
                    otherIncome,
                    grossIncome,
                    sssContribution,
                    philhealthContribution,
                    pagibigContribution,
                    incomeTaxContribution,
                    sssLoan,
                    pagibigLoan,
                    facultySavingsDeposit,
                    facultySavingsLoan,
                    salaryLoans,
                    otherLoans,
                    totalDeductions,
                    netIncome);

                payslipForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UPD_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                MessageBox.Show("Payslip updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void New_Click(object sender, EventArgs e)
        {
            ClearAllFields();
            MessageBox.Show("Form cleared for new entry.", "New Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ValidateInputs()
        {
            return !string.IsNullOrEmpty(EmpNum.Text) &&
                   !string.IsNullOrEmpty(RPH.Text) &&
                   !string.IsNullOrEmpty(NoHCF.Text) &&
                   !string.IsNullOrEmpty(GI.Text) &&
                   !string.IsNullOrEmpty(NI.Text);
        }

        private void ClearAllFields()
        {
            EmpNum.Clear();
            RPH.Clear();
            NoHCF.Clear();
            hRPH.Clear();
            hNoHCO.Clear();
            oRPH.Clear();
            oNoHCO.Clear();
            QDS.Clear();
            PD.Clear();
            SSSL.Clear();
            PIL.Clear();
            FSD.Clear();
            FSL.Clear();
            SL.Clear();
            OL.Clear();
            GI.Clear();
            NI.Clear();
            TD.Clear();

            ClearReadOnlyField(Dept);
            ClearReadOnlyField(ICO);
            ClearReadOnlyField(hICO);
            ClearReadOnlyField(oICO);
            ClearReadOnlyField(FN);
            ClearReadOnlyField(MN);
            ClearReadOnlyField(SN);
            ClearReadOnlyField(textBox4);
            ClearReadOnlyField(ES);
            ClearReadOnlyField(DESI);
            ClearReadOnlyField(PIC);
            ClearReadOnlyField(PHC);
            ClearReadOnlyField(SSSC);
            ClearReadOnlyField(ITC);
        }

        private void ClearReadOnlyField(TextBox textBox)
        {
            bool isReadOnly = textBox.ReadOnly;
            textBox.ReadOnly = false;
            textBox.Clear();
            textBox.ReadOnly = isReadOnly;
        }
    }
}
