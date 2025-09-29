using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fraction_Calculator
{
    public partial class Form1 : Form
    {
        private string operation = ""; // Default operation
        public Form1()
        {
            InitializeComponent();
            // Set tab order according to your specified names
            txtNumerator1.TabIndex = 0;
            txtDenominator1.TabIndex = 1;
            txtNumerator2.TabIndex = 2;
            txtDenominator2.TabIndex = 3;
            btnCalculate.TabIndex = 4;
            // Set radio button tab indexes
            rbtnAdd.TabIndex = 5;
            rbtnSubtract.TabIndex = 6;
            rbtnMultiply.TabIndex = 7;
            rbtnDivide.TabIndex = 8;
            // Ensure form is keyboard-navigable
            this.KeyPreview = true;
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            PerformCalculation();
        }
        private void PerformCalculation()
        {
            try
            {
                Fraction fraction1 = new Fraction(txtNumerator1.Text, txtDenominator1.Text);
                Fraction fraction2 = new Fraction(txtNumerator2.Text, txtDenominator2.Text);
                Fraction result = null;

                switch (operation)
                {
                    case "+":
                        result = fraction1 + fraction2;
                        break;
                    case "-":
                        result = fraction1 - fraction2;
                        break;
                    case "*":
                        result = fraction1 * fraction2;
                        break;
                    case "/":
                        result = fraction1 / fraction2;
                        break;
                    default:
                        throw new InvalidOperationException("Invalid operation");
                }
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void rbtnAdd_CheckedChanged(object sender, EventArgs e)
        {
            operation = "+";
        }
        private void rbtnSubtract_CheckedChanged(object sender, EventArgs e)
        {
            operation = "-";
        }
        private void rbtnMultiply_CheckedChanged(object sender, EventArgs e)
        {
            operation = "*";
        }
        private void rbtnDivide_CheckedChanged(object sender, EventArgs e)
        {
            operation = "/";
        }
        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (char.IsDigit(e.KeyChar) || e.KeyChar == '\b' || e.KeyChar == '-')
                {
                    if ((textBox.Name == "txtDenominator1" || textBox.Name == "txtDenominator2") && e.KeyChar == '0' && textBox.Text.Length == 0)
                    {
                        e.Handled = true; // Discard the '0'
                        MessageBox.Show("Denominator cannot be zero!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }
                else
                {
                    e.Handled = true; // Discard invalid input
                    MessageBox.Show("Invalid input: Only numeric values are allowed!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}