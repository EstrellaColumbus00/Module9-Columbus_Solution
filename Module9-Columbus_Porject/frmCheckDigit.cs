using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
 * Estrella Columbus 
 * Class: Obj-Orient Prg Using C#
 * Due Date: November 7th, 2025 
 */

namespace Module9_Columbus_Porject
{
    public partial class frmCheckDigit : Form
    {
        public frmCheckDigit()
        {
            InitializeComponent();
            this.AcceptButton = btnProcess;
            this.CancelButton = btnExit;
        }
       

        private void frmCheckDigit_Load(object sender, EventArgs e)
        {


        }

        private void lblAccount_Click(object sender, EventArgs e) { }
        private void lblConfirm_Click(object sender, EventArgs e) { }
        private void lblPayment_Click(object sender, EventArgs e) { }
        private void lblMessageArea_Click(object sender, EventArgs e) { }

        private void txtAccount_TextChanged(object sender, EventArgs e) { }
        private void txtConfirm_TextChanged(object sender, EventArgs e) { }
        private void txtPayment_TextChanged(object sender, EventArgs e) { }
        private string ValidateInputs(string account, string confirm, string paymentText, out decimal payment)
        {
            payment = 0;

            // Empty check
            if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(confirm) || string.IsNullOrEmpty(paymentText))
                return "Error: All fields must be filled.";

            // Length check
            if (account.Length < 8 || account.Length > 10)
                return "Error: Account number must be between 8 and 10 digits.";

            // Numeric check
            if (!account.All(char.IsDigit) || !confirm.All(char.IsDigit))
                return "Error: Account numbers must be numeric.";

            // Match check
            if (account != confirm)
                return "Error: Account numbers do not match.";

            // Check-digit validation (only for 8-digit accounts)
            if (account.Length == 8 && !IsValidCheckDigit(account))
                return "Error: Invalid check digit in account number.";

            // Payment validation
            if (!decimal.TryParse(paymentText, System.Globalization.NumberStyles.Currency, null, out payment))
                return "Error: Payment amount must be a valid currency value.";

            return "";
        }
        private bool IsValidCheckDigit(string account)
        {
            int sum = 0;
            for (int i = 0; i < 7; i++)
                sum += int.Parse(account[i].ToString());

            int expectedCheckDigit = sum % 10;
            int actualCheckDigit = int.Parse(account[7].ToString());

            return expectedCheckDigit == actualCheckDigit;
        }
        private string BuildSuccessMessage(string account, decimal payment)
        {
            string formattedPayment = payment.ToString("C");
            string date = DateTime.Now.ToString("MMMM dd");
            return $"A payment of {formattedPayment} was applied to account {account} on {date}.";
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            string account = txtAccount.Text.Trim();
            string confirm = txtConfirm.Text.Trim();
            string paymentText = txtPayment.Text.Trim();
            lblMessageArea.Text = "";

            string error = ValidateInputs(account, confirm, paymentText, out decimal payment);
            if (!string.IsNullOrEmpty(error))
            {
                lblMessageArea.Text = error;
                return;
            }

            lblMessageArea.Text = BuildSuccessMessage(account, payment);
        }
  
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAccount.Clear();
            txtConfirm.Clear();
            txtPayment.Clear();
            lblMessageArea.Text = ""; 
            txtAccount.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}
